namespace GiayPho.Models;

public record Shoe(int Id, string Name, string Category, string Description, int OldPrice, int Price, string Image);

public record Storefront(
    IReadOnlyList<Shoe> Shoes, IReadOnlyList<string> Categories,
    string? Search, string? Category, string? Sort, int Page, int PageCount, int Total);
