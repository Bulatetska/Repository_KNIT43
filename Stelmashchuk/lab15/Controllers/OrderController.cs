using Lab15Mvc.Data;
using Lab15Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab15Mvc.Controllers;

[Authorize]
public class OrderController : Controller
{
    private readonly AppDbContext _db;

    public OrderController(AppDbContext db)
    {
        _db = db;
    }

    // Сторінка оформлення замовлення (GET)
    public IActionResult PlaceOrder(string source = "direct")
    {
        ViewBag.Products = _db.Products.ToList();
        ViewBag.Source = source;
        return View(new Order());
    }

    // Обробка форми замовлення та збереження в БД (POST)
    [HttpPost]
    public IActionResult PlaceOrder(Order order)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Products = _db.Products.ToList();
            return View(order);
        }

        order.OrderDate = DateTime.Now;
        _db.Orders.Add(order);
        _db.SaveChanges();

        TempData["Message"] = "Замовлення успішно додано до бази даних!";
        return RedirectToAction(nameof(List));
    }

    // Список усіх замовлень
    public IActionResult List()
    {
        var orders = _db.Orders.Include(o => o.Product).ToList();
        return View(orders);
    }
}
