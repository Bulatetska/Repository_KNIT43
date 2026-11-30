using Lab15Mvc.Data;
using Lab15Mvc.Filters;
using Lab15Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lab15Mvc.Controllers;

public class ProductController : Controller
{
    private readonly AppDbContext _db;

    public ProductController(AppDbContext db)
    {
        _db = db;
    }

    [AllowAnonymous]
    public IActionResult List(bool showAll = false)
    {
        var products = _db.Products.ToList();
        ViewBag.ShowAll = showAll;
        return View(products);
    }

    [Authorize]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [Authorize]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid)
        {
            return View(product);
        }

        _db.Products.Add(product);
        _db.SaveChanges();
        return RedirectToAction(nameof(List));
    }

    [Authorize]
    [CheckPositiveId]
    public IActionResult Edit(int id)
    {
        var product = _db.Products.Find(id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    [HttpPost]
    [Authorize]
    [CheckPositiveId]
    public IActionResult Edit(int id, Product product)
    {
        if (id != product.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(product);
        }

        _db.Products.Update(product);
        _db.SaveChanges();
        return RedirectToAction(nameof(List));
    }

    [Authorize]
    [CheckPositiveId]
    public IActionResult Delete(int id)
    {
        var product = _db.Products.Find(id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize]
    [CheckPositiveId]
    public IActionResult DeleteConfirmed(int id)
    {
        var product = _db.Products.Find(id);
        if (product != null)
        {
            _db.Products.Remove(product);
            _db.SaveChanges();
        }
        return RedirectToAction(nameof(List));
    }
}
