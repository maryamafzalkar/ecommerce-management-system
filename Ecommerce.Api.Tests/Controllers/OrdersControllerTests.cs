using Ecommerce.Api.Controllers;
using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using Xunit;

namespace Ecommerce.Api.Tests.Controllers;

public class OrdersControllerTests
{
    private readonly Mock<IOrderService> _orderServiceMock;
    private readonly OrdersController _controller;

    public OrdersControllerTests()
    {
        _orderServiceMock = new Mock<IOrderService>();
        _controller = new OrdersController(_orderServiceMock.Object);
    }

    private void SetUser(int userId)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };

        var identity = new ClaimsIdentity(claims, "Test");
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };
    }

    [Fact]
    public async Task GetOrders_ReturnsOk_WhenOrdersExist()
    {
        SetUser(1);

        var orders = new List<OrderDto>
        {
            new OrderDto
            {
                Id = 10,
                TotalAmount = 100,
                Status = "Pending"
            }
        };

        _orderServiceMock
            .Setup(s => s.GetOrdersAsync(1))
            .ReturnsAsync(orders);

        var result = await _controller.GetOrders();

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(orders, okResult.Value);
    }

    [Fact]
    public async Task GetOrders_ReturnsUnauthorized_WhenUserIdIsMissing()
    {
        SetUser(0);

        _controller.ControllerContext.HttpContext.User =
            new ClaimsPrincipal(new ClaimsIdentity());

        var result = await _controller.GetOrders();

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task Checkout_ReturnsBadRequest_WhenRequestIdIsMissing()
    {
        SetUser(1);

        var result = await _controller.Checkout(null);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(
            "A valid checkout request ID is required.",
            badRequest.Value);
    }

    [Fact]
    public async Task Checkout_ReturnsOk_WhenCheckoutSucceeds()
    {
        SetUser(1);

        var requestId = Guid.NewGuid();

        var response = new CheckoutResponseDto
        {
            OrderId = 10,
            TotalAmount = 100,
            Status = "Pending",
            Message = "Checkout completed successfully."
        };

        _orderServiceMock
            .Setup(s => s.CheckoutAsync(1, requestId))
            .ReturnsAsync(OrderServiceResult<CheckoutResponseDto>.Success(response));

        var result = await _controller.Checkout(requestId);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(response, okResult.Value);
    }

    [Fact]
    public async Task Checkout_ReturnsConflict_WhenServiceReturnsConflict()
    {
        SetUser(1);

        var requestId = Guid.NewGuid();

        _orderServiceMock
            .Setup(s => s.CheckoutAsync(1, requestId))
            .ReturnsAsync(
                OrderServiceResult<CheckoutResponseDto>.Failure(
                    409,
                    "Not enough stock"));

        var result = await _controller.Checkout(requestId);

       var conflictResult = Assert.IsType<ObjectResult>(result);
Assert.Equal(409, conflictResult.StatusCode);
        Assert.Equal("Not enough stock", conflictResult.Value);
    }
}
