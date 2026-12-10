using Ecommerce.Api.Data;
using Ecommerce.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Ecommerce.Api.Services.Interfaces;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]


public class ProductsController : ControllerBase
{
   private readonly EcommerceDbContext _context;
private readonly IProductService _productService;

public ProductsController(
    EcommerceDbContext context,
    IProductService productService)
{
    _context = context;
    _productService = productService;
}


[HttpGet]
[AllowAnonymous]
public async Task<ActionResult<IEnumerable<Product>>> GetProducts(
    string? search,
    string? sort)
{
    var products = await _productService.GetProductsAsync(search, sort);

    return Ok(products);
}
 [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct(Product product)
{
    if (Regex.IsMatch(product.Name, @"<[^>]*>") ||
    Regex.IsMatch(product.Description, @"<[^>]*>"))
{
    return BadRequest("Product name or description contains invalid characters.");
}
if (product.Price < 0 || product.StockQuantity < 0)
{
    return BadRequest("Price and stock quantity cannot be negative.");
}
    var categoryExists = await _context.Categories
    .AnyAsync(c => c.Id == product.CategoryId);

if (!categoryExists)
{
    return BadRequest("Category does not exist.");
}
    _context.Products.Add(product);
    await _context.SaveChangesAsync();

    return Ok( product);
}


[Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
[HttpPut("{id}")]
public async Task<IActionResult> UpdateProduct(int id, Product product)
{
    if (id != product.Id)
    {
        return BadRequest();
    }

    if (Regex.IsMatch(product.Name, @"<[^>]*>") ||
    Regex.IsMatch(product.Description, @"<[^>]*>"))
{
    return BadRequest("Product name or description contains invalid characters.");
}
if (product.Price < 0 || product.StockQuantity < 0)
{
    return BadRequest("Price and stock quantity cannot be negative.");
}


    var existingProduct = await _context.Products.FindAsync(id);

    if (existingProduct == null)
    {
        return NotFound();
    }
     var categoryExists = await _context.Categories
    .AnyAsync(c => c.Id == product.CategoryId);

   if (!categoryExists)
{
       return BadRequest("Category does not exist.");
}
    existingProduct.Name = product.Name;
    existingProduct.Description = product.Description;
    existingProduct.Price = product.Price;
    existingProduct.StockQuantity = product.StockQuantity;
    existingProduct.CategoryId = product.CategoryId;

    await _context.SaveChangesAsync();

    return Ok(existingProduct);
}



[Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteProduct(int id)
{
    var product = await _context.Products.FindAsync(id);

    if (product == null)
    {
        return NotFound("Product not found.");
    }

    var hasOrders = await _context.OrderItems
        .AnyAsync(item => item.ProductId == id);

    if (hasOrders)
    {
        return Conflict(
            "This product cannot be deleted because it belongs to an order.");
    }

    var isInCart = await _context.CartItems
        .AnyAsync(item => item.ProductId == id);

    if (isInCart)
    {
        return Conflict(
            "This product cannot be deleted because it is in a shopping cart.");
    }

    _context.Products.Remove(product);
    await _context.SaveChangesAsync();

    return NoContent();
}
}