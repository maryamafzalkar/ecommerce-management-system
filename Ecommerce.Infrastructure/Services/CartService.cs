
using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Services;

public class CartService : ICartService
{
    private readonly EcommerceDbContext _context;

    public CartService(EcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<CartDto?> GetOrCreateCartAsync(int userId)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (customer == null)
        {
            return null;
        }

        var cart = await _context.Carts
            .FirstOrDefaultAsync(c => c.CustomerId == customer.Id);

        if (cart == null)
        {
            cart = new Domain.Entities.Cart
            {
                CustomerId = customer.Id
            };

            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
        }

        return new CartDto
        {
            CartId = cart.Id,
            CustomerId = customer.Id
        };
    }
}

