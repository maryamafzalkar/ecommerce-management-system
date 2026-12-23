
using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class OrderItemsController : ControllerBase
{
    private readonly IOrderItemsService _orderItemsService;

    public OrderItemsController(IOrderItemsService orderItemsService)
    {
        _orderItemsService = orderItemsService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderItemAdminDto>>> GetOrderItems()
    {
        var items = await _orderItemsService.GetOrderItemsAsync();
        return Ok(items);
    }
}
