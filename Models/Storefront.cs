namespace GiayPho.Models;

public record Shoe(int Id, string Name, string Category, string Description, int OldPrice, int Price, string Image)
{
    public string Brand { get; init; } = "Chưa cập nhật";
    public string Gender { get; init; } = "Chưa cập nhật";
    public int[] Sizes { get; init; } = Enumerable.Range(36, 9).ToArray();
}

public record Storefront(
    IReadOnlyList<Shoe> Shoes, IReadOnlyList<string> Categories, IReadOnlyList<string> Brands,
    IReadOnlyList<int> Sizes, CatalogFilters Filters, int Page, int PageCount, int Total);
