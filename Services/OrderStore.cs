using GiayPho.Data;
using GiayPho.Models;
using Microsoft.EntityFrameworkCore;

namespace GiayPho.Services;

public sealed class OrderStore(IDbContextFactory<GiayPhoDbContext> contextFactory)
{
    public int CreateOrder(string customerName, string customerEmail, IReadOnlyList<OrderItem> items)
    {
        if (items.Count == 0) throw new ArgumentException("An order must contain at least one item.", nameof(items));

        var createdAt = DateTime.Now;
        var order = new OrderEntity
        {
            OrderNumber = $"GP-{createdAt:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            CustomerName = customerName,
            CustomerEmail = customerEmail,
            CreatedAt = createdAt,
            Status = OrderStatuses.New,
            TotalAmount = items.Sum(item => (long)item.UnitPrice * item.Quantity),
            Items = items.Select(item => new OrderItemEntity
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Size = item.Size,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity
            }).ToList()
        };

        using var db = contextFactory.CreateDbContext();
        db.Orders.Add(order);
        db.SaveChanges();
        return order.Id;
    }

    public AdminOrdersViewModel GetOrders(
        DateOnly? date, string? status, string? orderNumber, string? customerName, int page = 1)
    {
        const int pageSize = 10;
        using var db = contextFactory.CreateDbContext();
        var query = db.Orders.AsNoTracking().Include(order => order.Items).AsQueryable();

        if (date.HasValue)
        {
            var start = date.Value.ToDateTime(TimeOnly.MinValue);
            var end = start.AddDays(1);
            query = query.Where(order => order.CreatedAt >= start && order.CreatedAt < end);
        }
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(order => order.Status == status);
        if (!string.IsNullOrWhiteSpace(orderNumber))
            query = query.Where(order => order.OrderNumber.Contains(orderNumber));
        if (!string.IsNullOrWhiteSpace(customerName))
            query = query.Where(order => order.CustomerName.Contains(customerName));

        var total = query.Count();
        var pageCount = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, pageCount);
        var orders = query.OrderByDescending(order => order.CreatedAt).ThenByDescending(order => order.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .AsEnumerable().Select(ToSummary).ToArray();
        return new AdminOrdersViewModel(date, status, orderNumber, customerName, orders, page, pageCount, total);
    }

    public OrderDetailsViewModel? GetOrder(int id)
    {
        using var db = contextFactory.CreateDbContext();
        var order = db.Orders.AsNoTracking().Include(item => item.Items)
            .SingleOrDefault(item => item.Id == id);
        if (order is null) return null;

        var items = order.Items.Select(item => new OrderItem(
            item.ProductId, item.ProductName, item.Size, item.UnitPrice, item.Quantity)).ToArray();
        return new OrderDetailsViewModel(ToSummary(order), items);
    }

    public bool UpdateStatus(int id, string status)
    {
        if (!OrderStatuses.All.Contains(status, StringComparer.Ordinal)) return false;
        using var db = contextFactory.CreateDbContext();
        var order = db.Orders.SingleOrDefault(item => item.Id == id);
        if (order is null) return false;
        order.Status = status;
        db.SaveChanges();
        return true;
    }

    public RevenueTotals GetRevenue(DateOnly date)
    {
        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var monthStart = new DateTime(date.Year, date.Month, 1);
        var yearStart = new DateTime(date.Year, 1, 1);
        using var db = contextFactory.CreateDbContext();
        return new RevenueTotals(
            RevenueBetween(db, dayStart, dayStart.AddDays(1)),
            RevenueBetween(db, monthStart, monthStart.AddMonths(1)),
            RevenueBetween(db, yearStart, yearStart.AddYears(1)));
    }

    public IReadOnlyDictionary<DateOnly, long> GetDailyRevenue(DateOnly start, DateOnly end)
    {
        var startAt = start.ToDateTime(TimeOnly.MinValue);
        var endAt = end.AddDays(1).ToDateTime(TimeOnly.MinValue);
        using var db = contextFactory.CreateDbContext();
        return db.Orders.AsNoTracking()
            .Where(order => (order.Status == OrderStatuses.Paid || order.Status == OrderStatuses.Shipped)
                && order.CreatedAt >= startAt && order.CreatedAt < endAt)
            .GroupBy(order => order.CreatedAt.Date)
            .Select(group => new { Date = group.Key, Amount = group.Sum(order => order.TotalAmount) })
            .AsEnumerable()
            .ToDictionary(item => DateOnly.FromDateTime(item.Date), item => item.Amount);
    }

    private static long RevenueBetween(GiayPhoDbContext db, DateTime start, DateTime end) =>
        db.Orders.AsNoTracking()
            .Where(order => (order.Status == OrderStatuses.Paid || order.Status == OrderStatuses.Shipped)
                && order.CreatedAt >= start && order.CreatedAt < end)
            .Select(order => (long?)order.TotalAmount)
            .Sum() ?? 0;

    private static OrderSummary ToSummary(OrderEntity order) => new(
        order.Id, order.OrderNumber, order.CustomerName, order.CustomerEmail, order.CreatedAt,
        order.TotalAmount, order.Status, order.Items.Sum(item => item.Quantity));
}
