using GiayPho.Models;
using GiayPho.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiayPho.Controllers;

[Authorize(Roles = "Admin")]
public sealed class AdminController(ProductStore productStore, IWebHostEnvironment environment) : Controller
{
    [HttpGet]
    public IActionResult Dashboard()
    {
        var products = productStore.All;
        return View(new AdminDashboardViewModel
        {
            ProductCount = products.Count,
            CategoryCount = products.Select(product => product.Category).Distinct(StringComparer.OrdinalIgnoreCase).Count(),
            FeaturedProducts = products.Take(3).ToArray()
        });
    }

    [HttpGet]
    public IActionResult Index(int page = 1, string? search = null, string? brand = null, string? category = null)
    {
        const int pageSize = 12;
        var catalog = productStore.All;
        search = search?.Trim();
        if (category == "Lifestyle / Đi hằng ngày") category = "Lifestyle";
        var query = catalog.Where(product =>
            (string.IsNullOrWhiteSpace(search) || product.Name.Contains(search, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrEmpty(brand) || product.Brand == brand) &&
            (string.IsNullOrEmpty(category) || product.Category == category));
        var total = query.Count();
        var pageCount = Math.Max(1, (total + pageSize - 1) / pageSize);
        page = Math.Clamp(page, 1, pageCount);
        var products = query.Skip((page - 1) * pageSize).Take(pageSize).ToArray();
        return View(new AdminProductListViewModel
        {
            Products = products, Page = page, PageCount = pageCount, Total = total, CatalogTotal = catalog.Count,
            Search = search, Brand = brand, Category = category,
            Brands = catalog.Select(product => product.Brand).Distinct().Order().ToArray(),
            Categories = catalog.Select(product => product.Category).Distinct().Order().ToArray()
        });
    }

    [HttpGet]
    public IActionResult Create() => View(PrepareForm(new ProductFormModel()));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormModel model)
    {
        if (model.ImageFile is null) ModelState.AddModelError(nameof(model.ImageFile), "Vui lòng chọn ảnh sản phẩm.");
        if (!ModelState.IsValid) return View(PrepareForm(model));
        var image = await SaveImageAsync(model.ImageFile!);
        productStore.Add(model, image);
        TempData["AdminMessage"] = "Đã thêm sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var shoe = productStore.Find(id);
        return shoe is null ? NotFound() : View(PrepareForm(ProductFormModel.FromShoe(shoe)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormModel model)
    {
        var existing = productStore.Find(model.Id);
        if (existing is null) return NotFound();
        model.Image = existing.Image;
        if (!ModelState.IsValid) return View(PrepareForm(model));
        var image = existing.Image;
        if (model.ImageFile is not null) image = await SaveImageAsync(model.ImageFile);
        if (!productStore.Update(model, image.Trim()))
            return NotFound();
        TempData["AdminMessage"] = "Đã cập nhật sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        productStore.Delete(id);
        TempData["AdminMessage"] = "Đã xóa sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    private ProductFormModel PrepareForm(ProductFormModel model)
    {
        var products = productStore.All;
        model.AvailableBrands = ProductFormModel.Brands.Concat(products.Select(product => product.Brand))
            .Append(model.Brand).Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase).Order().ToArray();
        model.AvailableCategories = ProductFormModel.Categories.Concat(products.Select(product => product.Category))
            .Append(model.Category).Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase).Order().ToArray();
        return model;
    }

    private async Task<string> SaveImageAsync(IFormFile image)
    {
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
            throw new InvalidOperationException("Định dạng ảnh không được hỗ trợ.");

        var fileName = $"product-{Guid.NewGuid():N}{extension}";
        var imagesPath = Path.Combine(environment.WebRootPath, "images");
        Directory.CreateDirectory(imagesPath);
        await using var stream = System.IO.File.Create(Path.Combine(imagesPath, fileName));
        await image.CopyToAsync(stream);
        return fileName;
    }
}
