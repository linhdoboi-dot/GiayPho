namespace GiayPho.Models;

public sealed class CheckoutCartLine
{
    public int ProductId { get; set; }
    public int? Size { get; set; }
    public int Quantity { get; set; }
}

public sealed record OrderSummary(
    int Id, string OrderNumber, string CustomerName, string CustomerEmail,
    DateTime CreatedAt, long TotalAmount, string Status, int ItemCount);

public sealed record OrderItem(
    int? ProductId, string ProductName, int? Size, int UnitPrice, int Quantity);

public sealed record OrderDetailsViewModel(OrderSummary Order, IReadOnlyList<OrderItem> Items);

public sealed record AdminOrdersViewModel(
    DateOnly? SelectedDate, string? Status, string? OrderNumber, string? CustomerName,
    IReadOnlyList<OrderSummary> Orders, int Page, int PageCount, int Total);

public sealed record DailyRevenue(DateOnly Date, long Amount);

public sealed record RevenueTotals(long Day, long Month, long Year);

public sealed record AdminRevenueViewModel(
    DateOnly SelectedDate, long DayRevenue, long MonthRevenue, long YearRevenue,
    IReadOnlyList<DailyRevenue> DailyRevenue)
{
    public long ChartMaximum => Math.Max(1, DailyRevenue.Max(point => point.Amount));
}

public sealed record OrderReceiptViewModel(string OrderNumber, long TotalAmount, int ItemCount);

public static class OrderStatuses
{
    public const string New = "New";
    public const string Shipped = "Shipped";
    public const string Paid = "Paid";
    public const string Cancelled = "Cancelled";

    public static IReadOnlyList<string> All { get; } = [New, Shipped, Paid, Cancelled];

    public static string Label(string status) => status switch
    {
        New => "Mới",
        Shipped => "Đã giao",
        Paid => "Đã thanh toán",
        Cancelled => "Đã hủy",
        _ => status
    };
}
