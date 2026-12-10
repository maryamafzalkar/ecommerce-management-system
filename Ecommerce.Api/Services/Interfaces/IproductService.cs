using Ecommerce.Api.Models;

namespace Ecommerce.Api.Services.Interfaces;

public interface IProductService
{
    Task<IEnumerable<Product>> GetProductsAsync(
        string? search,
        string? sort);
}
