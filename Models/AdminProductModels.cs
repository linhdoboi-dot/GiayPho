using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace GiayPho.Models;

public sealed class AdminProductListViewModel
{
    public required IReadOnlyList<Shoe> Products { get; init; }
    public int Page { get; init; }
    public int PageCount { get; init; }
    public int Total { get; init; }
    public int CatalogTotal { get; init; }
    public string? Search { get; init; }
    public string? Brand { get; init; }
    public string? Category { get; init; }
    public IReadOnlyList<string> Brands { get; init; } = [];
    public IReadOnlyList<string> Categories { get; init; } = [];
    public bool HasFilters => !string.IsNullOrWhiteSpace(Search) || !string.IsNullOrEmpty(Brand) || !string.IsNullOrEmpty(Category);
}

public sealed class AdminDashboardViewModel
{
    public int ProductCount { get; init; }
    public int CategoryCount { get; init; }
    public IReadOnlyList<Shoe> FeaturedProducts { get; init; } = Array.Empty<Shoe>();
}

public sealed class ProductFormModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập danh mục.")]
    public string Category { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập thương hiệu.")]
    public string Brand { get; set; } = "";

    [Required]
    public string Gender { get; set; } = "Unisex";

    public int[] Sizes { get; set; } = [];

    public static readonly string[] Genders = ["Nam", "Nữ", "Unisex", "Chưa cập nhật"];
    public static readonly string[] Categories = ["Lifestyle", "Chạy bộ", "Bóng rổ", "Tập luyện", "Sandal", "Giày tây"];
    public static readonly string[] Brands = ["Nike", "Adidas", "Puma", "New Balance", "Vans", "Converse", "Jordan", "Khác"];

    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
    public IReadOnlyList<string> AvailableBrands { get; set; } = [];

    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
    public IReadOnlyList<string> AvailableCategories { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Genders.Contains(Gender))
            yield return new ValidationResult("Vui lòng chọn giới tính hợp lệ.", [nameof(Gender)]);
        if (Sizes.Length == 0 || Sizes.Any(size => size < 30 || size > 50))
            yield return new ValidationResult("Chọn ít nhất một size từ 30 đến 50.", [nameof(Sizes)]);
        if (Price is < 0)
            yield return new ValidationResult("Giá giảm không được nhỏ hơn 0.", [nameof(Price)]);
        if (Price is > 0 && Price > OldPrice)
            yield return new ValidationResult("Giá giảm không được lớn hơn giá gốc.", [nameof(Price)]);
    }

    [Required(ErrorMessage = "Vui lòng nhập mô tả.")]
    public string Description { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Giá cũ phải lớn hơn 0.")]
    public int OldPrice { get; set; }

    public int? Price { get; set; } = 0;

    public string Image { get; set; } = "";

    public IFormFile? ImageFile { get; set; }

    public static ProductFormModel FromShoe(Shoe shoe) => new()
    {
        Id = shoe.Id, Name = shoe.Name, Category = shoe.Category, Description = shoe.Description,
        OldPrice = shoe.OldPrice, Price = shoe.Price, Image = shoe.Image,
        Brand = shoe.Brand, Gender = shoe.Gender, Sizes = shoe.Sizes
    };
}
