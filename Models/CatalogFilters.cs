namespace GiayPho.Models;

public sealed class CatalogFilters
{
    public string? Search { get; set; }
    public string[] Brands { get; set; } = [];
    public string[] Types { get; set; } = [];
    public int[] Sizes { get; set; } = [];
    public int? MinPrice { get; set; }
    public int? MaxPrice { get; set; }
    public bool OnSale { get; set; }
    public string? Sort { get; set; }
    public bool IsActive => !string.IsNullOrWhiteSpace(Search) || Brands.Length > 0
        || Types.Length > 0 || Sizes.Length > 0
        || MinPrice.HasValue || MaxPrice.HasValue || OnSale || Sort is "asc" or "desc";
}
