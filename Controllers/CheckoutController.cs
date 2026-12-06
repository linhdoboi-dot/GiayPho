using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiayPho.Controllers;

[Authorize(Roles = "User")]
public sealed class CheckoutController : Controller
{
    [HttpGet]
    public IActionResult Success()
    {
        var orderId = $"GP-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(100000, 1000000)}";
        return View("Success", orderId);
    }
}
