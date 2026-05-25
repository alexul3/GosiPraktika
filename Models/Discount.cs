using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models;

public class Discount
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Code { get; set; }            // например, "SUMMER2026"

    [MaxLength(500)]
    public string Description { get; set; }

    [Required]
    [Column(TypeName = "decimal(5,2)")]
    public decimal DiscountPercent { get; set; } // 15.00 = 15%

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;

    // Скидка может применяться к товарам
    public ICollection<Product> Products { get; set; } = new List<Product>();

    // Скидка может применяться к заказам
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}