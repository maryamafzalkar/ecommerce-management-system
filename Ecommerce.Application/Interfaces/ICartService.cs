
using Ecommerce.Application.DTOs;

namespace Ecommerce.Application.Interfaces;

public interface ICartService
{
    Task<CartDto?> GetOrCreateCartAsync(int userId);
}

