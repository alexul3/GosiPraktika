using Microsoft.EntityFrameworkCore;
using Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service;


public class FavoriteService
{
    private readonly ApplicationDbContext _context;

    public FavoriteService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> AddToFavoritesAsync(int userId, int productId)
    {
        var user = await _context.Users
            .Include(u => u.FavoriteProducts)
            .FirstOrDefaultAsync(u => u.Id == userId);
        var product = await _context.Products.FindAsync(productId);

        if (user == null || product == null)
            return false;

        if (user.FavoriteProducts.Any(p => p.Id == productId))
            return false;   // уже в избранном

        user.FavoriteProducts.Add(product);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveFromFavoritesAsync(int userId, int productId)
    {
        var user = await _context.Users
            .Include(u => u.FavoriteProducts)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return false;

        var product = user.FavoriteProducts.FirstOrDefault(p => p.Id == productId);
        if (product == null)
            return false;

        user.FavoriteProducts.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<ProductDto>> GetFavoritesAsync(int userId)
    {
        var favorites = await _context.Users
            .Where(u => u.Id == userId)
            .SelectMany(u => u.FavoriteProducts)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                IsFavorite = true   // раз мы их получаем из избранного, то true
            })
            .ToListAsync();

        return favorites;
    }
}