using Microsoft.EntityFrameworkCore;
using Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service;


public class ProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProductDto?> GetProductByIdAsync(int productId, int? userId)
    {
        var product = await _context.Products
            .Include(p => p.Discount)
            .FirstOrDefaultAsync(p => p.Id == productId);
        if (product == null) return null;

        bool hasDiscount = product.Discount != null
            && product.Discount.IsActive
            && product.Discount.StartDate <= DateTime.UtcNow
            && product.Discount.EndDate >= DateTime.UtcNow;

        decimal? discountedPrice = null;
        if (hasDiscount)
            discountedPrice = product.Price * (100 - product.Discount!.DiscountPercent) / 100;

        bool isFavorite = false;
        if (userId.HasValue)
        {
            isFavorite = await _context.Users
                .Where(u => u.Id == userId.Value)
                .AnyAsync(u => u.FavoriteProducts.Any(p => p.Id == productId));
        }

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            DiscountedPrice = discountedPrice,
            StockQuantity = product.StockQuantity,
            IsFavorite = isFavorite,
            HasDiscount = hasDiscount
        };
    }

    public async Task<List<ProductDto>> GetProductsAsync(ProductListRequest request, int? userId)
    {
        var query = _context.Products
            .Include(p => p.Discount)   // обязательно для проверки скидки
            .AsQueryable();

        // Поиск по названию
        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(p => p.Name.Contains(request.Search));

        // Фильтр "только со скидкой"
        if (request.OnlyDiscounted == true)
        {
            query = query.Where(p => p.Discount != null
                && p.Discount.IsActive
                && p.Discount.StartDate <= DateTime.UtcNow
                && p.Discount.EndDate >= DateTime.UtcNow);
        }

        // Сортировка
        query = request.SortBy?.ToLower() switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            _ => query.OrderBy(p => p.Name)
        };

        // Пагинация
        query = query.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize);

        var products = await query.ToListAsync();

        // Избранное пользователя
        HashSet<int> favoriteIds = new();
        if (userId.HasValue)
        {
            favoriteIds = (await _context.Users
                .Where(u => u.Id == userId.Value)
                .SelectMany(u => u.FavoriteProducts.Select(p => p.Id))
                .ToListAsync())
                .ToHashSet();
        }

        return products.Select(p =>
        {
            bool hasDiscount = p.Discount != null
                && p.Discount.IsActive
                && p.Discount.StartDate <= DateTime.UtcNow
                && p.Discount.EndDate >= DateTime.UtcNow;

            decimal? discountedPrice = null;
            if (hasDiscount)
                discountedPrice = p.Price * (100 - p.Discount!.DiscountPercent) / 100;

            return new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DiscountedPrice = discountedPrice,
                StockQuantity = p.StockQuantity,
                IsFavorite = favoriteIds.Contains(p.Id),
                HasDiscount = hasDiscount
            };
        }).ToList();
    }
}
