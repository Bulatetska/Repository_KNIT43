using System.ComponentModel.DataAnnotations;

namespace Lab15Mvc.Models;

public class Order
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Оберіть продукт")]
    public int ProductId { get; set; }

    public Product? Product { get; set; }

    [Required(ErrorMessage = "Введіть ім'я замовника")]
    public string CustomerName { get; set; } = string.Empty;

    [Range(1, 100, ErrorMessage = "Кількість від 1 до 100")]
    public int Quantity { get; set; } = 1;

    public DateTime OrderDate { get; set; } = DateTime.Now;
}
