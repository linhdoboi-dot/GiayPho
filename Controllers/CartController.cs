using Microsoft.AspNetCore.Mvc;

namespace GiayPho.Controllers;

public class CartController : Controller
{
    public IActionResult Index()
    {
        if (User.IsInRole("Admin")) return RedirectToAction("Index", "Home");
        return View();
    }
}
