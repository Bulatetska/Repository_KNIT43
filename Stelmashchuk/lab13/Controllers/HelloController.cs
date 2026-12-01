using Microsoft.AspNetCore.Mvc;

namespace HelloMvcApp.Controllers;

public class HelloController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Message()
    {
        return Content("Вітаю! Це ваш перший контролер у ASP.NET Core MVC.");
    }
}
