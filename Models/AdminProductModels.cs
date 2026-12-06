using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace GiayPho.Models;

public sealed class AdminProductListViewModel
{
    public required IReadOnlyList<Shoe> Products { get; init; }
    public int Page { get; init; }
    public int PageCount { get; init; }
    public int Total { get; init; }
}

public sealed class AdminDashboardViewModel
{
    public int ProductCount { get; init; }
    public int CategoryCount { get; init; }
    public IReadOnlyList<Shoe> FeaturedProducts { get; init; } = Array.Empty<Shoe>();
}

public sealed class ProductFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập danh mục.")]
    public string Category { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập mô tả.")]
    public string Description { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Giá cũ phải lớn hơn 0.")]
    public int OldPrice { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Giá bán phải lớn hơn 0.")]
    public int Price { get; set; }

    public string Image { get; set; } = "";

    public IFormFile? ImageFile { get; set; }

    public static ProductFormModel FromShoe(Shoe shoe) => new()
    {
        Id = shoe.Id, Name = shoe.Name, Category = shoe.Category, Description = shoe.Description,
        OldPrice = shoe.OldPrice, Price = shoe.Price, Image = shoe.Image
    };
}
