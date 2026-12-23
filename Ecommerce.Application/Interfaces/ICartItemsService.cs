
using Ecommerce.Application.DTOs;

namespace Ecommerce.Application.Interfaces;

public interface ICartItemsService
{
    Task<CartItemsResponseDto?> GetCartItemsAsync(int userId);

    Task<CartServiceResult> AddToCartAsync(
        int userId,
        int productId,
        int quantity);

    Task<CartServiceResult> RemoveFromCartAsync(
        int userId,
        int cartItemId);

    Task<CartServiceResult> UpdateQuantityAsync(
        int userId,
        int cartItemId,
        int quantity);
}

public class CartServiceResult
{
    public bool IsSuccess { get; set; }

    public int StatusCode { get; set; }

    public string? ErrorMessage { get; set; }

    public object? Data { get; set; }
}
