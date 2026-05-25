// Auth DTOs
using System.ComponentModel.DataAnnotations;

public class CreateOrderRequest
{
    public List<CreateOrderItemRequest> Items { get; set; }
    public string? DiscountCode { get; set; }
}

public class CreateOrderItemRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

// UpdateOrderRequest.cs
public class UpdateOrderRequest
{
    public List<CreateOrderItemRequest> Items { get; set; }
    public string? DiscountCode { get; set; }   // null – оставить без изменений; иначе обновить
}

public class RegisterRequest
{
    [Required, MaxLength(100)]
    public string Username { get; set; }
    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; }
    [Required, MinLength(6)]
    public string Password { get; set; }
}

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }
}

public class AuthResponse
{
    public string Token { get; set; }
    public string Username { get; set; }
}

// Product DTOs
public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountedPrice { get; set; }  // цена с учётом скидки
    public int StockQuantity { get; set; }
    public bool IsFavorite { get; set; }
    public bool HasDiscount { get; set; }
}

public class ProductListRequest
{
    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public bool? OnlyDiscounted { get; set; }  // true – только со скидкой
}

public class FavoriteRequest
{
    public int ProductId { get; set; }
}

// Order DTOs
// OrderDto.cs (добавлено поле DiscountCode)
public class OrderDto
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; }
    public decimal TotalAmount { get; set; }
    public string? DiscountCode { get; set; }
    public List<OrderItemDto> Items { get; set; }
}

public class OrderItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}