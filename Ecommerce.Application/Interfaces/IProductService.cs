
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<Product>> GetProductsAsync(
        string? search,
        string? sort);

    Task<Product?> CreateProductAsync(Product product);
    Task<Product?> UpdateProductAsync(int id, Product product);
    Task<bool> DeleteProductAsync(int id);
}
