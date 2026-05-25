using Microsoft.EntityFrameworkCore;
using Models;
using Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service;


public class OrderService
{
    private readonly ApplicationDbContext _context;

    public OrderService(ApplicationDbContext context) => _context = context;

    public async Task<OrderDto?> CreateOrderAsync(int userId, CreateOrderRequest request)
    {
        if (request.Items == null || !request.Items.Any())
            return null;

        var user = await _context.Users.FindAsync(userId);
        if (user == null) return null;

        var order = new Order
        {
            UserId = userId,
            Status = OrderStatus.Created,
            OrderDate = DateTime.UtcNow,
            OrderItems = new List<OrderItem>()
        };

        decimal total = 0;
        foreach (var item in request.Items)
        {
            var product = await _context.Products
                .Include(p => p.Discount)
                .FirstOrDefaultAsync(p => p.Id == item.ProductId);
            if (product == null || product.StockQuantity < item.Quantity) return null;

            decimal unitPrice = product.Price;
            if (product.Discount != null && product.Discount.IsActive &&
                product.Discount.StartDate <= DateTime.UtcNow && product.Discount.EndDate >= DateTime.UtcNow)
            {
                unitPrice = product.Price * (100 - product.Discount.DiscountPercent) / 100;
            }

            order.OrderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = unitPrice
            });
            product.StockQuantity -= item.Quantity;
            total += unitPrice * item.Quantity;
        }

        // Применение промокода
        if (!string.IsNullOrWhiteSpace(request.DiscountCode))
        {
            var discount = await _context.Discounts
                .FirstOrDefaultAsync(d => d.Code == request.DiscountCode && d.IsActive &&
                    d.StartDate <= DateTime.UtcNow && d.EndDate >= DateTime.UtcNow);
            if (discount != null)
            {
                order.DiscountId = discount.Id;
                total = total * (100 - discount.DiscountPercent) / 100;
            }
        }

        order.TotalAmount = total;
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return MapOrderToDto(order);
    }

    public async Task<OrderDto?> UpdateOrderAsync(int userId, int orderId, UpdateOrderRequest request)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .Include(o => o.Discount)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order == null || order.Status != OrderStatus.Created) return null;
        if (request.Items == null || !request.Items.Any()) return null;

        // Возвращаем старые товары на склад
        foreach (var item in order.OrderItems)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product != null)
                product.StockQuantity += item.Quantity;
        }

        _context.OrderItems.RemoveRange(order.OrderItems);
        order.OrderItems.Clear();

        decimal total = 0;
        foreach (var item in request.Items)
        {
            var product = await _context.Products
                .Include(p => p.Discount)
                .FirstOrDefaultAsync(p => p.Id == item.ProductId);
            if (product == null || product.StockQuantity < item.Quantity) return null;

            decimal unitPrice = product.Price;
            if (product.Discount != null && product.Discount.IsActive &&
                product.Discount.StartDate <= DateTime.UtcNow && product.Discount.EndDate >= DateTime.UtcNow)
            {
                unitPrice = product.Price * (100 - product.Discount.DiscountPercent) / 100;
            }

            order.OrderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = unitPrice
            });
            product.StockQuantity -= item.Quantity;
            total += unitPrice * item.Quantity;
        }

        // Обработка промокода
        if (request.DiscountCode != null) // явно передан (может быть пустой строкой)
        {
            if (!string.IsNullOrWhiteSpace(request.DiscountCode))
            {
                var discount = await _context.Discounts
                    .FirstOrDefaultAsync(d => d.Code == request.DiscountCode && d.IsActive &&
                        d.StartDate <= DateTime.UtcNow && d.EndDate >= DateTime.UtcNow);
                if (discount != null)
                {
                    order.DiscountId = discount.Id;
                    total = total * (100 - discount.DiscountPercent) / 100;
                }
                else
                {
                    order.DiscountId = null; // код недействителен, скидка сбрасывается
                }
            }
            else
            {
                order.DiscountId = null; // пустая строка – сброс скидки
            }
        }
        // если request.DiscountCode == null, оставляем существующую скидку

        order.TotalAmount = total;
        await _context.SaveChangesAsync();
        return MapOrderToDto(order);
    }

    public async Task<bool> DeleteOrderAsync(int userId, int orderId)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order == null || order.Status != OrderStatus.Created) return false;

        foreach (var item in order.OrderItems)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product != null)
                product.StockQuantity += item.Quantity;
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<OrderDto>> GetUserOrdersAsync(int userId)
    {
        var orders = await _context.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .Include(o => o.Discount)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return orders.Select(MapOrderToDto).ToList();
    }

    public async Task<OrderDto?> GetUserOrderByIdAsync(int userId, int orderId)
    {
        var order = await _context.Orders
            .Where(o => o.Id == orderId && o.UserId == userId)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .Include(o => o.Discount)
            .FirstOrDefaultAsync();

        return order == null ? null : MapOrderToDto(order);
    }

    private OrderDto MapOrderToDto(Order o)
    {
        return new OrderDto
        {
            Id = o.Id,
            OrderDate = o.OrderDate,
            Status = o.Status.ToString(),
            TotalAmount = o.TotalAmount,
            DiscountCode = o.Discount?.Code,
            Items = o.OrderItems.Select(oi => new OrderItemDto
            {
                ProductId = oi.ProductId,
                ProductName = oi.Product?.Name ?? "",
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            }).ToList()
        };
    }
}
