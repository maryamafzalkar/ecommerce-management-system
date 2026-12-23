
using Ecommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartItemsController : ControllerBase
{
    private readonly ICartItemsService _cartItemsService;

    public CartItemsController(ICartItemsService cartItemsService)
    {
        _cartItemsService = cartItemsService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCartItems()
    {
        var userIdValue = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await _cartItemsService.GetCartItemsAsync(userId);

        if (result == null)
            return NotFound("Customer profile not found.");

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(
        int productId,
        int quantity)
    {
        var userIdValue = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await _cartItemsService.AddToCartAsync(
            userId, productId, quantity);

        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result.ErrorMessage);

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveFromCart(int id)
    {
        var userIdValue = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await _cartItemsService.RemoveFromCartAsync(
            userId, id);

        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result.ErrorMessage);

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateQuantity(
        int id,
        int quantity)
    {
        var userIdValue = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await _cartItemsService.UpdateQuantityAsync(
            userId, id, quantity);

        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, result.ErrorMessage);

        return Ok(result.Data);
    }
}
