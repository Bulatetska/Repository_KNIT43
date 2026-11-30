using System.ComponentModel.DataAnnotations;

namespace Lab15Mvc.Models;

public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть ім'я користувача")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть email")]
    [EmailAddress(ErrorMessage = "Некоректний email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть пароль")]
    public string Password { get; set; } = string.Empty;

    public string Role { get; set; } = "User";
}
