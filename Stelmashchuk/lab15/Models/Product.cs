using System.ComponentModel.DataAnnotations;

namespace Lab15Mvc.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть назву продукту")]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 1000000, ErrorMessage = "Ціна повинна бути більше 0")]
    public decimal Price { get; set; }

    public string Description { get; set; } = string.Empty;

    public string Category { get; set; } = "Загальне";
}
