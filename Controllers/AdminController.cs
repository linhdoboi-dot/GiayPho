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
    public IActionResult Index(int page = 1)
    {
        const int pageSize = 8;
        var total = productStore.All.Count;
        var pageCount = Math.Max(1, (total + pageSize - 1) / pageSize);
        page = Math.Clamp(page, 1, pageCount);
        var products = productStore.All.Skip((page - 1) * pageSize).Take(pageSize).ToArray();
        return View(new AdminProductListViewModel { Products = products, Page = page, PageCount = pageCount, Total = total });
    }

    [HttpGet]
    public IActionResult Create() => View(new ProductFormModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormModel model)
    {
        if (model.ImageFile is null) ModelState.AddModelError(nameof(model.ImageFile), "Vui lòng chọn ảnh sản phẩm.");
        if (!ModelState.IsValid) return View(model);
        var image = await SaveImageAsync(model.ImageFile!);
        productStore.Add(model.Name.Trim(), model.Category.Trim(), model.Description.Trim(), model.OldPrice, model.Price, image);
        TempData["AdminMessage"] = "Đã thêm sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var shoe = productStore.Find(id);
        return shoe is null ? NotFound() : View(ProductFormModel.FromShoe(shoe));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var image = model.Image;
        if (model.ImageFile is not null) image = await SaveImageAsync(model.ImageFile);
        if (!productStore.Update(model.Id, model.Name.Trim(), model.Category.Trim(), model.Description.Trim(), model.OldPrice, model.Price, image.Trim()))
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
