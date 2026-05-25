using Models;
using System.ComponentModel.DataAnnotations;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Username { get; set; }

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; }

    [Required]
    public string PasswordHash { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Один пользователь имеет много заказов
    public ICollection<Order> Orders { get; set; } = new List<Order>();

    // Многие ко многим: избранные товары
    public ICollection<Product> FavoriteProducts { get; set; } = new List<Product>();
}