using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data;

namespace Ecommerce.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly EcommerceDbContext _context;

    public OrderService(EcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<OrderDto>> GetOrdersAsync(int userId)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.Customer != null &&
                        o.Customer.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                Items = o.OrderItems.Select(item => new OrderItemDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product != null
                        ? item.Product.Name
                        : "Unknown Product",
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<OrderServiceResult<CheckoutResponseDto>> CheckoutAsync(
        int userId,
        Guid requestId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            var customer = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (customer == null)
            {
                return OrderServiceResult<CheckoutResponseDto>.Failure(
                    404, "Customer profile not found.");
            }

            var existingOrder = await _context.Orders
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.CustomerId == customer.Id &&
                    o.CheckoutRequestId == requestId);

            if (existingOrder != null)
            {
                return OrderServiceResult<CheckoutResponseDto>.Success(
                    new CheckoutResponseDto
                    {
                        OrderId = existingOrder.Id,
                        TotalAmount = existingOrder.TotalAmount,
                        Status = existingOrder.Status,
                        Message = "Order already placed successfully."
                    });
            }

            var cart = await _context.Carts
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerId == customer.Id);

            if (cart == null)
            {
                return OrderServiceResult<CheckoutResponseDto>.Failure(
                    404, "Cart not found.");
            }

            var cartItems = await _context.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.CartId == cart.Id)
                .OrderBy(ci => ci.ProductId)
                .ThenBy(ci => ci.Id)
                .ToListAsync();

            if (cartItems.Count == 0)
            {
                return OrderServiceResult<CheckoutResponseDto>.Failure(
                    400, "Cart is empty.");
            }

            if (cartItems.Any(item =>
                item.Quantity <= 0 || item.Product == null))
            {
                return OrderServiceResult<CheckoutResponseDto>.Failure(
                    400, "Your cart contains an invalid item.");
            }

            var order = new Order
            {
                CustomerId = customer.Id,
                CheckoutRequestId = requestId,
                TotalAmount = cartItems.Sum(
                    item => item.Quantity * item.Product!.Price),
                Status = "Pending"
            };

            foreach (var item in cartItems)
            {
                var updatedRows = await _context.Products
                    .Where(p =>
                        p.Id == item.ProductId &&
                        p.StockQuantity >= item.Quantity)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(
                            p => p.StockQuantity,
                            p => p.StockQuantity - item.Quantity));

                if (updatedRows == 0)
                {
                    return OrderServiceResult<CheckoutResponseDto>.Failure(
                        409,
                        $"Not enough stock for product: {item.Product!.Name}");
                }

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product!.Price
                });
            }

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return OrderServiceResult<CheckoutResponseDto>.Success(
                new CheckoutResponseDto
                {
                    OrderId = order.Id,
                    TotalAmount = order.TotalAmount,
                    Status = order.Status,
                    Message = "Checkout completed successfully."
                });
        }
        catch (Exception exception) when (IsCheckoutConflict(exception))
        {
            await transaction.RollbackAsync();

            return OrderServiceResult<CheckoutResponseDto>.Failure(
                409,
                "Checkout conflicted with another request. " +
                "Retry with the same request ID.");
        }
        catch
{
    await transaction.RollbackAsync();
    throw;
}
    }

public async Task<IEnumerable<AdminOrderDto>> GetAllOrdersAsync()
{
    return await _context.Orders
        .AsNoTracking()
        .OrderByDescending(o => o.OrderDate)
        .Select(o => new AdminOrderDto
        {
            Id = o.Id,
            CustomerId = o.CustomerId,
            OrderDate = o.OrderDate,
            TotalAmount = o.TotalAmount,
            Status = o.Status,
            Items = o.OrderItems.Select(item => new OrderItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.Product != null
                    ? item.Product.Name
                    : "Unknown Product",
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        })
        .ToListAsync();
}

public async Task<OrderServiceResult<AdminOrderDto>> UpdateOrderStatusAsync(
    int orderId,
    string requestedStatus)
{
    var order = await _context.Orders
        .Include(o => o.OrderItems)
            .ThenInclude(item => item.Product)
        .FirstOrDefaultAsync(o => o.Id == orderId);

    if (order == null)
    {
        return new OrderServiceResult<AdminOrderDto>
        {
            IsSuccess = false,
            StatusCode = 404,
            ErrorMessage = "Order not found."
        };
    }

    var nextStatus = order.Status switch
    {
        "Pending" => "Processing",
        "Processing" => "Shipped",
        "Shipped" => "Delivered",
        _ => null
    };

    if (nextStatus == null || requestedStatus != nextStatus)
    {
        return new OrderServiceResult<AdminOrderDto>
        {
            IsSuccess = false,
            StatusCode = 400,
            ErrorMessage = "Invalid order status transition."
        };
    }

    order.Status = nextStatus;

    await _context.SaveChangesAsync();

    var result = new AdminOrderDto
    {
        Id = order.Id,
        CustomerId = order.CustomerId,
        OrderDate = order.OrderDate,
        TotalAmount = order.TotalAmount,
        Status = order.Status,
        Items = order.OrderItems.Select(item => new OrderItemDto
        {
            ProductId = item.ProductId,
            ProductName = item.Product?.Name ?? "Unknown Product",
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice
        }).ToList()
    };

    return new OrderServiceResult<AdminOrderDto>
    {
        IsSuccess = true,
        StatusCode = 200,
        Data = result
    };
}


    private static bool IsCheckoutConflict(Exception exception)
    {
        for (
            Exception? current = exception;
            current != null;
            current = current.InnerException)
        {
            if (current is PostgresException postgresException &&
                postgresException.SqlState is "40001" or "40P01" or "23505")
            {
                return true;
            }
        }

        return false;
    }
}