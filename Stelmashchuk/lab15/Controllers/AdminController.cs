using Lab15Mvc.Data;
using Lab15Mvc.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lab15Mvc.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    // Панель адміністратора: управління користувачами та продуктами
    public IActionResult Index()
    {
        ViewBag.Users = _db.Users.ToList();
        ViewBag.Products = _db.Products.ToList();
        return View();
    }

    [HttpPost]
    [CheckPositiveId]
    public IActionResult DeleteUser(int id)
    {
        var user = _db.Users.Find(id);
        if (user != null)
        {
            _db.Users.Remove(user);
            _db.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [CheckPositiveId]
    public IActionResult ToggleRole(int id)
    {
        var user = _db.Users.Find(id);
        if (user != null)
        {
            user.Role = user.Role == "Admin" ? "User" : "Admin";
            _db.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [CheckPositiveId]
    public IActionResult DeleteProduct(int id)
    {
        var product = _db.Products.Find(id);
        if (product != null)
        {
            _db.Products.Remove(product);
            _db.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }
}
