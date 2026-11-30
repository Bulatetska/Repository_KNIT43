using System.Security.Claims;
using Lab15Mvc.Data;
using Lab15Mvc.Filters;
using Lab15Mvc.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lab15Mvc.Controllers;

public class UserController : Controller
{
    private readonly AppDbContext _db;

    public UserController(AppDbContext db)
    {
        _db = db;
    }

    // Створення нового користувача (GET)
    [AllowAnonymous]
    public IActionResult Create()
    {
        return View();
    }

    // Створення нового користувача (POST)
    [HttpPost]
    [AllowAnonymous]
    public IActionResult Create(User user)
    {
        if (!ModelState.IsValid)
        {
            return View(user);
        }

        _db.Users.Add(user);
        _db.SaveChanges();
        return RedirectToAction(nameof(Details), new { id = user.Id });
    }

    // Відображення даних користувача
    [Authorize]
    [CheckPositiveId]
    public IActionResult Details(int id)
    {
        var user = _db.Users.Find(id);
        if (user == null)
        {
            return NotFound();
        }
        return View(user);
    }

    // Вхід на сайт (GET)
    [AllowAnonymous]
    public IActionResult Login()
    {
        return View();
    }

    // Вхід на сайт (POST)
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(string username, string password)
    {
        var user = _db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
        if (user == null)
        {
            ViewBag.Error = "Невірний логін або пароль";
            return View();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("UserId", user.Id.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        return RedirectToAction("Index", "Home");
    }

    // Вихід
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    // Сторінка доступу заборонено
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
