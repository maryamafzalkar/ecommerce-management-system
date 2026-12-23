
using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Services;

public class OrderItemsService : IOrderItemsService
{
    private readonly EcommerceDbContext _context;

    public OrderItemsService(EcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<OrderItemAdminDto>> GetOrderItemsAsync()
    {
        return await _context.OrderItems
            .AsNoTracking()
            .Select(item => new OrderItemAdminDto
            {
                Id = item.Id,
                OrderId = item.OrderId,
                ProductId = item.ProductId,
                ProductName = item.Product != null
                    ? item.Product.Name
                    : "Unknown Product",
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            })
            .ToListAsync();
    }
}
