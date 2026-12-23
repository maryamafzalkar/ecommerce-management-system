

using Ecommerce.Domain.Entities;
using Ecommerce.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
   private readonly IProductService _productService;

public ProductsController(IProductService productService)
{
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

[Authorize(Roles = "Admin")]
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

    var createdProduct = await _productService.CreateProductAsync(product);

    if (createdProduct == null)
    {
        return BadRequest("Category does not exist.");
    }

    return Ok(createdProduct);
}

[Authorize(Roles = "Admin")]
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

    var updatedProduct = await _productService.UpdateProductAsync(id, product);

    if (updatedProduct == null)
    {
        return NotFound("Product or category not found.");
    }

    return Ok(updatedProduct);
}

   [Authorize(Roles = "Admin")]
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteProduct(int id)
{
    var deleted = await _productService.DeleteProductAsync(id);

    if (!deleted)
    {
        return Conflict(
            "Product not found or cannot be deleted because it is used in an order or shopping cart.");
    }

    return NoContent();
}
}
