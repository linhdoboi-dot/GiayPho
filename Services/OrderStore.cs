using System.Globalization;
using GiayPho.Models;
using Microsoft.Data.Sqlite;

namespace GiayPho.Services;

public sealed class OrderStore
{
    private readonly string connectionString;

    public OrderStore(IWebHostEnvironment environment)
    {
        var databasePath = Path.Combine(environment.ContentRootPath, "App_Data", "products.db");
        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            ForeignKeys = true
        }.ToString();

        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = ReadSchemaScript();
        command.ExecuteNonQuery();
    }

    public int CreateOrder(string customerName, string customerEmail, IReadOnlyList<OrderItem> items)
    {
        if (items.Count == 0) throw new ArgumentException("An order must contain at least one item.", nameof(items));

        var createdAt = DateTime.Now;
        var orderNumber = $"GP-{createdAt:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var total = items.Sum(item => (long)item.UnitPrice * item.Quantity);

        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO Orders (OrderNumber, CustomerName, CustomerEmail, CreatedAt, TotalAmount, Status)
            VALUES ($orderNumber, $customerName, $customerEmail, $createdAt, $total, $status);
            SELECT last_insert_rowid();
            """;
        command.Parameters.AddWithValue("$orderNumber", orderNumber);
        command.Parameters.AddWithValue("$customerName", customerName);
        command.Parameters.AddWithValue("$customerEmail", customerEmail);
        command.Parameters.AddWithValue("$createdAt", FormatDateTime(createdAt));
        command.Parameters.AddWithValue("$total", total);
        command.Parameters.AddWithValue("$status", OrderStatuses.New);
        var orderId = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);

        command.CommandText = """
            INSERT INTO OrderItems (OrderId, ProductId, ProductName, Size, UnitPrice, Quantity)
            VALUES ($orderId, $productId, $productName, $size, $unitPrice, $quantity);
            """;
        command.Parameters.Clear();
        command.Parameters.AddWithValue("$orderId", orderId);
        command.Parameters.Add("$productId", SqliteType.Integer);
        command.Parameters.Add("$productName", SqliteType.Text);
        command.Parameters.Add("$size", SqliteType.Integer);
        command.Parameters.Add("$unitPrice", SqliteType.Integer);
        command.Parameters.Add("$quantity", SqliteType.Integer);
        foreach (var item in items)
        {
            command.Parameters["$productId"].Value = item.ProductId is null ? DBNull.Value : item.ProductId.Value;
            command.Parameters["$productName"].Value = item.ProductName;
            command.Parameters["$size"].Value = item.Size is null ? DBNull.Value : item.Size.Value;
            command.Parameters["$unitPrice"].Value = item.UnitPrice;
            command.Parameters["$quantity"].Value = item.Quantity;
            command.ExecuteNonQuery();
        }

        transaction.Commit();
        return orderId;
    }

    public IReadOnlyList<OrderSummary> GetOrders(DateOnly date)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT o.Id, o.OrderNumber, o.CustomerName, o.CustomerEmail, o.CreatedAt,
                o.TotalAmount, o.Status, COALESCE(SUM(i.Quantity), 0)
            FROM Orders AS o
            LEFT JOIN OrderItems AS i ON i.OrderId = o.Id
            WHERE date(o.CreatedAt) = $date
            GROUP BY o.Id
            ORDER BY o.CreatedAt DESC, o.Id DESC;
            """;
        command.Parameters.AddWithValue("$date", date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        using var reader = command.ExecuteReader();
        var orders = new List<OrderSummary>();
        while (reader.Read()) orders.Add(ReadSummary(reader));
        return orders;
    }

    public OrderDetailsViewModel? GetOrder(int id)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT o.Id, o.OrderNumber, o.CustomerName, o.CustomerEmail, o.CreatedAt,
                o.TotalAmount, o.Status, COALESCE(SUM(i.Quantity), 0)
            FROM Orders AS o
            LEFT JOIN OrderItems AS i ON i.OrderId = o.Id
            WHERE o.Id = $id
            GROUP BY o.Id;
            """;
        command.Parameters.AddWithValue("$id", id);
        OrderSummary order;
        using (var reader = command.ExecuteReader())
        {
            if (!reader.Read()) return null;
            order = ReadSummary(reader);
        }

        command.CommandText = """
            SELECT ProductId, ProductName, Size, UnitPrice, Quantity
            FROM OrderItems WHERE OrderId = $id ORDER BY Id;
            """;
        using var itemReader = command.ExecuteReader();
        var items = new List<OrderItem>();
        while (itemReader.Read())
        {
            items.Add(new OrderItem(
                itemReader.IsDBNull(0) ? null : itemReader.GetInt32(0),
                itemReader.GetString(1),
                itemReader.IsDBNull(2) ? null : itemReader.GetInt32(2),
                itemReader.GetInt32(3),
                itemReader.GetInt32(4)));
        }
        return new OrderDetailsViewModel(order, items);
    }

    public bool UpdateStatus(int id, string status)
    {
        if (!OrderStatuses.All.Contains(status, StringComparer.Ordinal)) return false;
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Orders SET Status = $status WHERE Id = $id;";
        command.Parameters.AddWithValue("$status", status);
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }

    public RevenueTotals GetRevenue(DateOnly date)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                COALESCE(SUM(CASE WHEN date(CreatedAt) = $date THEN TotalAmount ELSE 0 END), 0),
                COALESCE(SUM(CASE WHEN strftime('%Y-%m', CreatedAt) = $month THEN TotalAmount ELSE 0 END), 0),
                COALESCE(SUM(CASE WHEN strftime('%Y', CreatedAt) = $year THEN TotalAmount ELSE 0 END), 0)
            FROM Orders
            WHERE Status IN ($paid, $shipped);
            """;
        command.Parameters.AddWithValue("$date", date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$month", date.ToString("yyyy-MM", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$year", date.ToString("yyyy", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$paid", OrderStatuses.Paid);
        command.Parameters.AddWithValue("$shipped", OrderStatuses.Shipped);
        using var reader = command.ExecuteReader();
        reader.Read();
        return new RevenueTotals(reader.GetInt64(0), reader.GetInt64(1), reader.GetInt64(2));
    }

    public IReadOnlyDictionary<DateOnly, long> GetDailyRevenue(DateOnly start, DateOnly end)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT date(CreatedAt), COALESCE(SUM(TotalAmount), 0)
            FROM Orders
            WHERE Status IN ($paid, $shipped)
                AND date(CreatedAt) BETWEEN $start AND $end
            GROUP BY date(CreatedAt);
            """;
        command.Parameters.AddWithValue("$paid", OrderStatuses.Paid);
        command.Parameters.AddWithValue("$shipped", OrderStatuses.Shipped);
        command.Parameters.AddWithValue("$start", start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$end", end.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        using var reader = command.ExecuteReader();
        var revenue = new Dictionary<DateOnly, long>();
        while (reader.Read())
        {
            var day = DateOnly.ParseExact(reader.GetString(0), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            revenue[day] = reader.GetInt64(1);
        }
        return revenue;
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    private static OrderSummary ReadSummary(SqliteDataReader reader) => new(
        reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
        DateTime.Parse(reader.GetString(4), CultureInfo.InvariantCulture),
        reader.GetInt64(5), reader.GetString(6), reader.GetInt32(7));

    private static string FormatDateTime(DateTime value) => value.ToString("yyyy-MM-dd'T'HH:mm:ss.fff", CultureInfo.InvariantCulture);

    private static string ReadSchemaScript()
    {
        using var stream = typeof(OrderStore).Assembly.GetManifestResourceStream("GiayPho.Database.Orders.sql")
            ?? throw new InvalidOperationException("The Orders.sql initialization script is missing.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
