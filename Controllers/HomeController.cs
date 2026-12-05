using GiayPho.Models;
using Microsoft.AspNetCore.Mvc;

namespace GiayPho.Controllers;

public class HomeController : Controller
{
    private static readonly Shoe[] Catalog =
    [
        new(1, "Metro Sand", "Sneaker", "Giày tông cát, dễ phối cùng quần jeans.", 990000, 890000, "street.jpg"),
        new(2, "Pace Cloud", "Giày chạy bộ", "Giày chạy bộ tông sáng cho các buổi chạy hằng ngày.", 1340000, 1190000, "run.jpg"),
        new(3, "Court Chalk", "Sneaker", "Sneaker trắng với kiểu dáng cổ thấp.", 1190000, 990000, "classic.jpg"),
        new(4, "Campus Color", "Giày đi chơi", "Giày phối nhiều màu cho trang phục thường ngày.", 890000, 790000, "court.jpg"),
        new(5, "City High", "Giày đi chơi", "Giày cổ cao cho phong cách đường phố.", 1240000, 1090000, "daily.jpg"),
        new(6, "Red Sprint", "Giày chạy bộ", "Giày chạy bộ màu đỏ nổi bật.", 1490000, 1290000, "hero.jpg"),
        new(7, "Sunset Street", "Sneaker", "Sneaker phối cam và vàng.", 1350000, 1250000, "s07.jpg"),
        new(8, "Trail Olive", "Giày chạy bộ", "Giày chạy bộ màu xanh ô liu.", 1540000, 1390000, "s08.jpg"),
        new(9, "Mono Black", "Sneaker", "Sneaker đen với điểm nhấn trắng.", 1250000, 1050000, "s09.jpg"),
        new(10, "Skate Burgundy", "Giày đi chơi", "Giày cổ thấp màu đỏ rượu.", 950000, 850000, "s10.jpg"),
        new(11, "Wave Blue", "Sneaker", "Sneaker phối xanh và hồng.", 1640000, 1490000, "s11.jpg"),
        new(12, "Derby Walnut", "Giày tây", "Giày tây nâu với dây buộc.", 1790000, 1590000, "s12.jpg"),
        new(13, "Cloud Mint", "Giày chạy bộ", "Giày chạy bộ trắng phối màu pastel.", 1250000, 1150000, "s13.jpg"),
        new(14, "Shadow Knit", "Giày chạy bộ", "Giày chạy bộ tông xám đen.", 1340000, 1190000, "s14.jpg"),
        new(15, "Indoor Strike", "Giày thể thao", "Giày thể thao phối đen, trắng và đỏ.", 1190000, 990000, "s15.jpg"),
        new(16, "Pastel Ice", "Sneaker", "Sneaker trắng phối màu pastel.", 1450000, 1350000, "s16.jpg"),
        new(17, "Tempo Orange", "Giày chạy bộ", "Giày chạy bộ trắng với điểm nhấn cam.", 1600000, 1450000, "s17.jpg"),
        new(18, "Tempo Sunrise", "Giày chạy bộ", "Giày chạy bộ đế phối cam.", 1690000, 1490000, "s18.jpg"),
        new(19, "Block Orange", "Sneaker", "Sneaker đen cam với các mảng màu tương phản.", 1390000, 1290000, "s19.jpg"),
        new(20, "Suede Cream", "Giày đi chơi", "Giày cổ thấp tông kem.", 1070000, 920000, "s20.jpg"),
        new(21, "Varsity Red", "Sneaker", "Sneaker cổ cao phối đỏ và đen.", 1990000, 1790000, "s21.webp"),
        new(22, "Track Graphite", "Giày thể thao", "Giày thể thao tông xám với điểm nhấn đỏ.", 1220000, 1120000, "s22.jpg"),
        new(23, "Bounce Violet", "Giày chạy bộ", "Giày chạy bộ phối tím và hồng.", 1700000, 1550000, "s23.jpg"),
        new(24, "Oxford Cognac", "Giày tây", "Giày tây tông nâu cognac.", 1890000, 1690000, "s24.jpg"),
        new(25, "Canvas Ivory", "Giày đi chơi", "Giày vải cổ cao tông trắng ngà.", 850000, 750000, "s25.jpg"),
        new(26, "Canvas Cherry", "Giày đi chơi", "Giày vải cổ cao màu đỏ.", 970000, 820000, "s26.jpg"),
        new(27, "Retro Off White", "Sneaker", "Sneaker trắng ngà với điểm nhấn đỏ.", 1220000, 1020000, "s27.webp"),
        new(28, "Blush Avenue", "Sneaker", "Sneaker phối kem và hồng nhạt.", 1180000, 1080000, "s28.jpg"),
        new(29, "Retro High Red", "Sneaker", "Giày cổ cao phối đỏ, đen và trắng.", 1800000, 1650000, "s29.jpg"),
        new(30, "Volt Dash", "Giày chạy bộ", "Giày chạy bộ màu xanh neon.", 1720000, 1520000, "s30.jpg")
    ];

    public IActionResult Index(string? search, string? category, string? sort, int page = 1)
    {
        var categories = Catalog.Select(shoe => shoe.Category).Distinct().ToArray();
        var query = Catalog.Where(shoe =>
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
        var shoe = Catalog.FirstOrDefault(item => item.Id == id);
        return shoe is null ? NotFound() : View(shoe);
    }

    public IActionResult Error() => View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
}
