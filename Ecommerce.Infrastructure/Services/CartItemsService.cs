
using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data;

namespace Ecommerce.Infrastructure.Services;

public class CartItemsService : ICartItemsService
{
    private readonly EcommerceDbContext _context;

    public CartItemsService(EcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<CartItemsResponseDto?> GetCartItemsAsync(int userId)
    {
        var customer = await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (customer == null)
        {
            return null;
        }

        var cart = await _context.Carts
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CustomerId == customer.Id);

        if (cart == null)
        {
            return new CartItemsResponseDto();
        }

        var items = await _context.CartItems
            .AsNoTracking()
            .Where(ci => ci.CartId == cart.Id)
            .Select(ci => new CartItemDto
            {
                Id = ci.Id,
                CartId = ci.CartId,
                ProductId = ci.ProductId,
                ProductName = ci.Product != null
                    ? ci.Product.Name
                    : "Unknown Product",
                Quantity = ci.Quantity,
                UnitPrice = ci.UnitPrice
            })
            .ToListAsync();

        return new CartItemsResponseDto
        {
            Items = items,
            Total = items.Sum(item => item.Quantity * item.UnitPrice)
        };
    }

public async Task<CartServiceResult> AddToCartAsync(
    int userId,
    int productId,
    int quantity)
{
    if (quantity <= 0)
        return Failure(400, "Quantity must be greater than zero.");

    await using var transaction =
        await _context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable);

    try
    {
        var customer = await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (customer == null)
            return Failure(404, "Customer profile not found.");

        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
            return Failure(404, "Product not found.");

        if (quantity > product.StockQuantity)
            return Failure(400, "Not enough stock.");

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

        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(ci =>
                ci.CartId == cart.Id &&
                ci.ProductId == productId);

        if (existingItem != null)
        {
            var newQuantity = (long)existingItem.Quantity + quantity;

            if (newQuantity > product.StockQuantity)
                return Failure(400, "Not enough stock.");

            existingItem.Quantity = (int)newQuantity;
            existingItem.UnitPrice = product.Price;
        }
        else
        {
            _context.CartItems.Add(new Domain.Entities.CartItem
            {
                CartId = cart.Id,
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = product.Price
            });
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return Success();
    }
    catch (Exception exception) when (IsCartConflict(exception))
    {
        await transaction.RollbackAsync();

        return Failure(
            409,
            "Your cart changed during this request. Refresh your cart before trying again.");
    }
}
public async Task<CartServiceResult> RemoveFromCartAsync(
    int userId,
    int cartItemId)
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
            return Failure(404, "Customer profile not found.");

        var cart = await _context.Carts
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CustomerId == customer.Id);

        if (cart == null)
            return Failure(404, "Cart not found.");

        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(ci =>
                ci.Id == cartItemId &&
                ci.CartId == cart.Id);

        if (cartItem == null)
            return Failure(404, "Cart item not found.");

        _context.CartItems.Remove(cartItem);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return Success(204);
    }
    catch (Exception exception) when (
        exception is DbUpdateConcurrencyException ||
        IsCartConflict(exception))
    {
        await transaction.RollbackAsync();

        return Failure(
            409,
            "Your cart changed during this request. Refresh your cart before trying again.");
    }
}
public async Task<CartServiceResult> UpdateQuantityAsync(
    int userId,
    int cartItemId,
    int quantity)
{
    if (quantity <= 0)
        return Failure(400, "Quantity must be greater than zero.");

    await using var transaction =
        await _context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable);

    try
    {
        var customer = await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (customer == null)
            return Failure(404, "Customer profile not found.");

        var cart = await _context.Carts
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CustomerId == customer.Id);

        if (cart == null)
            return Failure(404, "Cart not found.");

        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(ci =>
                ci.Id == cartItemId &&
                ci.CartId == cart.Id);

        if (cartItem == null)
            return Failure(404, "Cart item not found.");

        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == cartItem.ProductId);

        if (product == null)
            return Failure(404, "Product not found.");

        if (quantity > cartItem.Quantity &&
            quantity > product.StockQuantity)
        {
            return Failure(400, "Not enough stock.");
        }

        cartItem.Quantity = quantity;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return Success(data: new
        {
            cartItem.Id,
            cartItem.Quantity
        });
    }
    catch (Exception exception) when (
        exception is DbUpdateConcurrencyException ||
        IsCartConflict(exception))
    {
        await transaction.RollbackAsync();

        return Failure(
            409,
            "Your cart changed during this request. Refresh your cart before trying again.");
    }
}
    private static CartServiceResult Success(
        int statusCode = 200,
        object? data = null)
    {
        return new CartServiceResult
        {
            IsSuccess = true,
            StatusCode = statusCode,
            Data = data
        };
    }

    private static CartServiceResult Failure(
        int statusCode,
        string message)
    {
        return new CartServiceResult
        {
            IsSuccess = false,
            StatusCode = statusCode,
            ErrorMessage = message
        };
    }

    private static bool IsCartConflict(Exception exception)
    {
        for (
            Exception? current = exception;
            current != null;
            current = current.InnerException)
        {
            if (current is not PostgresException postgresException)
            {
                continue;
            }

            if (postgresException.SqlState is "40001" or "40P01")
            {
                return true;
            }

            if (postgresException.SqlState == "23505" &&
                (postgresException.ConstraintName == "IX_Carts_CustomerId" ||
                 postgresException.ConstraintName ==
                    "IX_CartItems_CartId_ProductId"))
            {
                return true;
            }
        }

        return false;
    }
}
