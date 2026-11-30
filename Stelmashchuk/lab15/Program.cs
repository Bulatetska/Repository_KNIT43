using Lab15Mvc.Data;
using Lab15Mvc.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Додаємо MVC контролери та представлення
builder.Services.AddControllersWithViews();

// Підключаємо базу даних SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=lab15.db"));

// Налаштовуємо автентифікацію через Cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/User/Login";
        options.AccessDeniedPath = "/User/AccessDenied";
    });

var app = builder.Build();

// Автоматично створюємо БД та початкові дані, якщо БД порожня
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product { Name = "Ноутбук", Price = 25000, Description = "Навчальний ноутбук", Category = "Електроніка" },
            new Product { Name = "Мишка", Price = 550, Description = "Бездротова мишка", Category = "Аксесуари" },
            new Product { Name = "Клавіатура", Price = 1200, Description = "Механічна клавіатура", Category = "Аксесуари" }
        );
        db.SaveChanges();
    }

    if (!db.Users.Any())
    {
        db.Users.AddRange(
            new User { Username = "admin", Email = "admin@example.com", Password = "1234", Role = "Admin" },
            new User { Username = "student", Email = "student@example.com", Password = "1234", Role = "User" }
        );
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Читабельні маршрути з прихованими параметрами (showAll, source)
app.MapControllerRoute(
    name: "products-list",
    pattern: "products",
    defaults: new { controller = "Product", action = "List", showAll = true });

app.MapControllerRoute(
    name: "product-edit",
    pattern: "product/edit/{id}",
    defaults: new { controller = "Product", action = "Edit" });

app.MapControllerRoute(
    name: "product-delete",
    pattern: "product/delete/{id}",
    defaults: new { controller = "Product", action = "Delete" });

app.MapControllerRoute(
    name: "order-place",
    pattern: "order/place",
    defaults: new { controller = "Order", action = "PlaceOrder", source = "web" });

app.MapControllerRoute(
    name: "user-register",
    pattern: "user/register",
    defaults: new { controller = "User", action = "Create" });

app.MapControllerRoute(
    name: "user-profile",
    pattern: "user/profile/{id}",
    defaults: new { controller = "User", action = "Details" });

app.MapControllerRoute(
    name: "admin-panel",
    pattern: "admin",
    defaults: new { controller = "Admin", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
