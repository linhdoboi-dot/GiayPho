using System.Security.Claims;
using System.Text.Json;
using GiayPho.Models;
using GiayPho.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiayPho.Controllers;

[Authorize(Roles = "User")]
public sealed class CheckoutController(ProductStore productStore, OrderStore orderStore) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult PlaceOrder(string? cartJson)
    {
        List<CheckoutCartLine>? cart;
        try
        {
            cart = JsonSerializer.Deserialize<List<CheckoutCartLine>>(
                cartJson ?? "[]", new JsonSerializerOptions(JsonSerializerDefaults.Web));
        }
        catch (JsonException)
        {
            cart = null;
        }

        if (cart is null || cart.Count == 0 || cart.Count > 100)
            return CheckoutError("Giỏ hàng trống hoặc không hợp lệ.");

        var items = new List<OrderItem>();
        foreach (var line in cart)
        {
            if (line.ProductId <= 0 || line.Quantity is < 1 or > 99)
                return CheckoutError("Thông tin sản phẩm trong giỏ hàng không hợp lệ.");

            var product = productStore.Find(line.ProductId);
            if (product is null)
                return CheckoutError("Một sản phẩm trong giỏ không còn khả dụng. Vui lòng kiểm tra lại giỏ hàng.");
            if (line.Size is not null && !product.Sizes.Contains(line.Size.Value))
                return CheckoutError($"Size của sản phẩm {product.Name} không còn khả dụng.");
            if (product.Sizes.Length > 0 && line.Size is null)
                return CheckoutError($"Vui lòng chọn size cho sản phẩm {product.Name}.");

            items.Add(new OrderItem(product.Id, product.Name, line.Size, product.Price, line.Quantity));
        }

        var customerEmail = User.FindFirstValue(ClaimTypes.Email);
        var customerName = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(customerEmail) || string.IsNullOrWhiteSpace(customerName))
            return Forbid();

        var orderId = orderStore.CreateOrder(customerName, customerEmail, items);
        return RedirectToAction(nameof(Success), new { id = orderId });
    }

    [HttpGet]
    public IActionResult Success(int id)
    {
        var order = orderStore.GetOrder(id);
        var customerEmail = User.FindFirstValue(ClaimTypes.Email);
        if (order is null || !string.Equals(order.Order.CustomerEmail, customerEmail, StringComparison.OrdinalIgnoreCase))
            return NotFound();

        return View(new OrderReceiptViewModel(order.Order.OrderNumber, order.Order.TotalAmount, order.Order.ItemCount));
    }

    private IActionResult CheckoutError(string message)
    {
        TempData["CheckoutError"] = message;
        return RedirectToAction("Index", "Cart");
    }
}
