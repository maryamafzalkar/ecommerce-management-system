using Ecommerce.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var userIdValue = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var orders = await _orderService.GetOrdersAsync(userId);

        return Ok(orders);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult CreateOrder()
    {
        return StatusCode(
            410,
            "Direct order creation is no longer supported. " +
            "Use the checkout endpoint."
        );
    }

    [HttpPost("checkout")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Checkout(
        [FromHeader(Name = "Idempotency-Key")] Guid? requestId)
    {
        if (!requestId.HasValue || requestId.Value == Guid.Empty)
        {
            return BadRequest("A valid checkout request ID is required.");
        }

        var userIdValue = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var result = await _orderService.CheckoutAsync(
            userId,
            requestId.Value
        );

        if (!result.IsSuccess)
        {
            return StatusCode(
                result.StatusCode,
                result.ErrorMessage
            );
        }

        return Ok(result.Data);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult UpdateOrder(int id)
    {
        return StatusCode(
            410,
            "Direct order editing is no longer supported. " +
            "Use the admin order status endpoint."
        );
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult DeleteOrder(int id)
    {
        return StatusCode(
            410,
            "Order deletion is no longer supported. " +
            "Order history must be preserved."
        );
    }
}