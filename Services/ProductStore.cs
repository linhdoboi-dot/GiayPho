using GiayPho.Models;
using Microsoft.Data.Sqlite;

namespace GiayPho.Services;

public sealed class ProductStore
{
    private readonly string connectionString;

    public ProductStore(IWebHostEnvironment environment)
    {
        var directory = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(directory);
        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(directory, "products.db"), ForeignKeys = true
        }.ToString();
        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Products (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL, Category TEXT NOT NULL, Description TEXT NOT NULL,
                OldPrice INTEGER NOT NULL CHECK (OldPrice > 0),
                Price INTEGER NOT NULL CHECK (Price > 0 AND Price <= OldPrice),
                Image TEXT NOT NULL, Brand TEXT NOT NULL, Gender TEXT NOT NULL);
            CREATE TABLE IF NOT EXISTS ProductSizes (
                ProductId INTEGER NOT NULL REFERENCES Products(Id) ON DELETE CASCADE,
                Size INTEGER NOT NULL CHECK (Size BETWEEN 30 AND 50),
                PRIMARY KEY (ProductId, Size));
            """;
        command.ExecuteNonQuery();
        command.CommandText = "PRAGMA user_version;";
        var version = Convert.ToInt32(command.ExecuteScalar());
        if (version == 0)
        {
            foreach (var item in ProductSeed.Shoes)
            {
                var shoe = item with { Category = item.Category switch
                {
                    "Sneaker" or "Giày đi chơi" => "Lifestyle",
                    "Giày chạy bộ" => "Chạy bộ",
                    "Giày thể thao" => "Tập luyện",
                    _ => item.Category
                }};
                Insert(connection, transaction, shoe, preserveId: true);
            }
            command.CommandText = "PRAGMA user_version = 1;";
            command.ExecuteNonQuery();
        }
        if (version < 2)
        {
            command.CommandText = """
                UPDATE Products SET Brand=$brand
                WHERE Id=$id AND Name=$name AND Image=$image
                    AND (trim(Brand)='' OR Brand='Chưa cập nhật');
                """;
            command.Parameters.Add("$brand", SqliteType.Text);
            command.Parameters.Add("$id", SqliteType.Integer);
            command.Parameters.Add("$name", SqliteType.Text);
            command.Parameters.Add("$image", SqliteType.Text);
            foreach (var shoe in ProductSeed.Shoes)
            {
                command.Parameters["$brand"].Value = shoe.Brand;
                command.Parameters["$id"].Value = shoe.Id;
                command.Parameters["$name"].Value = shoe.Name;
                command.Parameters["$image"].Value = shoe.Image;
                command.ExecuteNonQuery();
            }
            command.CommandText = "PRAGMA user_version = 2;";
            command.Parameters.Clear();
            command.ExecuteNonQuery();
        }
        if (version < 3)
        {
            command.CommandText = "UPDATE Products SET Category='Lifestyle' WHERE Category='Lifestyle / Đi hằng ngày';";
            command.ExecuteNonQuery();
            command.CommandText = "PRAGMA user_version = 3;";
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    public IReadOnlyList<Shoe> All
    {
        get
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Category, Description, OldPrice, Price, Image, Brand, Gender FROM Products ORDER BY Id;";
            var shoes = new List<Shoe>();
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                    shoes.Add(new Shoe(reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                        reader.GetString(3), reader.GetInt32(4), reader.GetInt32(5), reader.GetString(6))
                        { Brand = reader.GetString(7), Gender = reader.GetString(8), Sizes = [] });
            }
            command.CommandText = "SELECT ProductId, Size FROM ProductSizes ORDER BY Size;";
            var sizes = new Dictionary<int, List<int>>();
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var id = reader.GetInt32(0);
                    if (!sizes.TryGetValue(id, out var list)) sizes[id] = list = [];
                    list.Add(reader.GetInt32(1));
                }
            }
            return shoes.Select(shoe => shoe with { Sizes = sizes.GetValueOrDefault(shoe.Id)?.ToArray() ?? [] }).ToArray();
        }
    }

    public Shoe? Find(int id) => All.FirstOrDefault(shoe => shoe.Id == id);

    public void Add(ProductFormModel model, string image)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        Insert(connection, transaction, ToShoe(model, image), preserveId: false);
        transaction.Commit();
    }

    public bool Update(ProductFormModel model, string image)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            UPDATE Products SET Name=$name, Category=$category, Description=$description,
                OldPrice=$oldPrice, Price=$price, Image=$image, Brand=$brand, Gender=$gender WHERE Id=$id;
            """;
        var shoe = ToShoe(model, image);
        Bind(command, shoe);
        if (command.ExecuteNonQuery() == 0) return false;
        SaveSizes(connection, transaction, shoe.Id, shoe.Sizes);
        transaction.Commit();
        return true;
    }

    public bool Delete(int id)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Products WHERE Id=$id;";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }

    private static Shoe ToShoe(ProductFormModel model, string image) => new(model.Id, model.Name.Trim(),
        model.Category.Trim(), model.Description.Trim(), model.OldPrice, model.Price, image)
        { Brand = model.Brand.Trim(), Gender = model.Gender, Sizes = model.Sizes.Distinct().Order().ToArray() };

    private static void Bind(SqliteCommand command, Shoe shoe)
    {
        command.Parameters.AddWithValue("$id", shoe.Id);
        command.Parameters.AddWithValue("$name", shoe.Name);
        command.Parameters.AddWithValue("$category", shoe.Category);
        command.Parameters.AddWithValue("$description", shoe.Description);
        command.Parameters.AddWithValue("$oldPrice", shoe.OldPrice);
        command.Parameters.AddWithValue("$price", shoe.Price);
        command.Parameters.AddWithValue("$image", shoe.Image);
        command.Parameters.AddWithValue("$brand", shoe.Brand);
        command.Parameters.AddWithValue("$gender", shoe.Gender);
    }

    private static void Insert(SqliteConnection connection, SqliteTransaction transaction, Shoe shoe, bool preserveId)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO Products (Id, Name, Category, Description, OldPrice, Price, Image, Brand, Gender)
            VALUES ($id, $name, $category, $description, $oldPrice, $price, $image, $brand, $gender);
            SELECT last_insert_rowid();
            """;
        Bind(command, shoe);
        if (!preserveId) command.Parameters["$id"].Value = DBNull.Value;
        var id = Convert.ToInt32(command.ExecuteScalar());
        SaveSizes(connection, transaction, id, shoe.Sizes);
    }

    private static void SaveSizes(SqliteConnection connection, SqliteTransaction transaction, int id, int[] sizes)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "DELETE FROM ProductSizes WHERE ProductId=$id;";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
        command.CommandText = "INSERT INTO ProductSizes (ProductId, Size) VALUES ($id, $size);";
        command.Parameters.Add("$size", SqliteType.Integer);
        foreach (var size in sizes.Distinct())
        {
            command.Parameters["$size"].Value = size;
            command.ExecuteNonQuery();
        }
    }
}
