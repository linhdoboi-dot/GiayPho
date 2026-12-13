using GiayPho.Models;
using GiayPho.Services;
using Microsoft.AspNetCore.Mvc;

namespace GiayPho.Controllers;

public sealed class HomeController(ProductStore productStore) : Controller
{
    public IActionResult Index([FromQuery] CatalogFilters filters, int page = 1, string? category = null)
    {
        var catalog = productStore.All;
        // Keep links using the previous category parameter working.
        if (filters.Types.Length == 0 && !string.IsNullOrWhiteSpace(category))
            filters.Types = [category switch
            {
                "Sneaker" or "Giày đi chơi" or "Lifestyle / Đi hằng ngày" => "Lifestyle",
                "Giày chạy bộ" => "Chạy bộ", "Giày thể thao" => "Tập luyện", _ => category
            }];
        filters.Types = filters.Types.Select(type => type == "Lifestyle / Đi hằng ngày" ? "Lifestyle" : type).Distinct().ToArray();
        if (!ModelState.IsValid)
            ModelState.AddModelError("", "Một số giá trị lọc không hợp lệ. Vui lòng kiểm tra lại.");
        if (filters.MinPrice < 0 || filters.MaxPrice < 0)
            ModelState.AddModelError("", "Khoảng giá phải lớn hơn hoặc bằng 0.");
        if (filters.MinPrice > filters.MaxPrice)
            ModelState.AddModelError("", "Giá từ không được lớn hơn giá đến.");
        var categories = catalog.Select(shoe => shoe.Category).Distinct().Order().ToArray();
        var brands = catalog.Select(shoe => shoe.Brand).Distinct().Order().ToArray();
        var sizes = catalog.SelectMany(shoe => shoe.Sizes).Distinct().Order().ToArray();
        var query = catalog.Where(shoe =>
            (string.IsNullOrWhiteSpace(filters.Search) || shoe.Name.Contains(filters.Search.Trim(), StringComparison.OrdinalIgnoreCase)) &&
            (filters.Brands.Length == 0 || filters.Brands.Contains(shoe.Brand)) &&
            (filters.Types.Length == 0 || filters.Types.Contains(shoe.Category)) &&
            (filters.Sizes.Length == 0 || filters.Sizes.Intersect(shoe.Sizes).Any()) &&
            (!filters.MinPrice.HasValue || shoe.Price >= filters.MinPrice) &&
            (!filters.MaxPrice.HasValue || shoe.Price <= filters.MaxPrice) &&
            (!filters.OnSale || shoe.Price < shoe.OldPrice));
        if (!ModelState.IsValid) query = Enumerable.Empty<Shoe>();

        query = filters.Sort switch
        {
            "asc" => query.OrderBy(shoe => shoe.Price),
            "desc" => query.OrderByDescending(shoe => shoe.Price),
            _ => query
        };

        const int pageSize = 12;
        var total = query.Count();
        var pageCount = Math.Max(1, (total + pageSize - 1) / pageSize);
        page = Math.Clamp(page, 1, pageCount);

        return View(new Storefront(query.Skip((page - 1) * pageSize).Take(pageSize).ToArray(),
            categories, brands, sizes, filters, page, pageCount, total));
    }

    public IActionResult Detail(int id)
    {
        var shoe = productStore.Find(id);
        return shoe is null ? NotFound() : View(shoe);
    }

    public IActionResult Error() => View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
}
