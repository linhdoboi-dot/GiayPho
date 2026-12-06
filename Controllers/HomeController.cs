using GiayPho.Models;
using GiayPho.Services;
using Microsoft.AspNetCore.Mvc;

namespace GiayPho.Controllers;

public sealed class HomeController(ProductStore productStore) : Controller
{
    public IActionResult Index(string? search, string? category, string? sort, int page = 1)
    {
        var catalog = productStore.All;
        var categories = catalog.Select(shoe => shoe.Category).Distinct().OrderBy(categoryName => categoryName).ToArray();
        var query = catalog.Where(shoe =>
            (string.IsNullOrWhiteSpace(search) || shoe.Name.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrEmpty(category) || shoe.Category == category));

        query = sort switch
        {
            "asc" => query.OrderBy(shoe => shoe.Price),
            "desc" => query.OrderByDescending(shoe => shoe.Price),
            _ => query
        };

        const int pageSize = 6;
        var total = query.Count();
        var pageCount = Math.Max(1, (total + pageSize - 1) / pageSize);
        page = Math.Clamp(page, 1, pageCount);

        return View(new Storefront(query.Skip((page - 1) * pageSize).Take(pageSize).ToArray(),
            categories, search, category, sort, page, pageCount, total));
    }

    public IActionResult Detail(int id)
    {
        var shoe = productStore.Find(id);
        return shoe is null ? NotFound() : View(shoe);
    }

    public IActionResult Error() => View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
}
