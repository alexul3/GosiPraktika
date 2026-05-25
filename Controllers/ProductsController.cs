using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Models;
using Service;
using Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Controllers;


[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;
    private readonly FavoriteService _favoriteService;

    public ProductsController(ProductService productService, FavoriteService favoriteService)
    {
        _productService = productService;
        _favoriteService = favoriteService;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        int? userId = null;
        if (User.Identity.IsAuthenticated)
            userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

        var product = await _productService.GetProductByIdAsync(id, userId);
        if (product == null) return NotFound();
        return Ok(product);
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetProducts([FromQuery] ProductListRequest request)
    {
        int? userId = null;
        if (User.Identity.IsAuthenticated)
        {
            userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        var products = await _productService.GetProductsAsync(request, userId);
        return Ok(products);
    }

    [HttpPost("{id}/favorite")]
    [Authorize]
    public async Task<IActionResult> AddToFavorites(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        var result = await _favoriteService.AddToFavoritesAsync(userId, id);
        if (!result)
            return BadRequest("Product already in favorites or does not exist.");
        return Ok();
    }

    [HttpDelete("{id}/favorite")]
    [Authorize]
    public async Task<IActionResult> RemoveFromFavorites(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        var result = await _favoriteService.RemoveFromFavoritesAsync(userId, id);
        if (!result)
            return NotFound("Product not found in favorites.");
        return NoContent();
    }
}