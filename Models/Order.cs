using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models;

public class Order
{
    [Key]
    public int Id { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public OrderStatus Status { get; set; } = OrderStatus.Created;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }   // итоговая сумма заказа

    // Связь с пользователем
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; }

    // Необязательная скидка на заказ (промокод)
    public int? DiscountId { get; set; }

    [ForeignKey(nameof(DiscountId))]
    public Discount Discount { get; set; }

    // Позиции заказа
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}


public enum OrderStatus
{
    Created,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}