using Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Product
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; }

    [MaxLength(1000)]
    public string Description { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    // Необязательная скидка на товар
    public int? DiscountId { get; set; }

    [ForeignKey(nameof(DiscountId))]
    public Discount Discount { get; set; }

    // Товар может быть во многих позициях заказа
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    // Многие ко многим: пользователи, добавившие товар в избранное
    public ICollection<User> UsersWhoFavorited { get; set; } = new List<User>();
}