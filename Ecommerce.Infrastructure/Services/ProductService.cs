
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly EcommerceDbContext _context;

    public ProductService(EcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetProductsAsync(
        string? search,
        string? sort)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                p.Name.Contains(search) ||
                p.Description.Contains(search) ||
                (p.Category != null && p.Category.Name.Contains(search)));
        }

        if (sort == "price_asc")
            query = query.OrderBy(p => p.Price);
        else if (sort == "price_desc")
            query = query.OrderByDescending(p => p.Price);
        else if (sort == "name_asc")
            query = query.OrderBy(p => p.Name);
        else if (sort == "name_desc")
            query = query.OrderByDescending(p => p.Name);

        return await query.ToListAsync();
    }
    public async Task<Product?> CreateProductAsync(Product product)
{
    var categoryExists = await _context.Categories
        .AnyAsync(c => c.Id == product.CategoryId);

    if (!categoryExists)
    {
        return null;
    }

    _context.Products.Add(product);
    await _context.SaveChangesAsync();

    return product;
}
public async Task<Product?> UpdateProductAsync(int id, Product product)
{
    var existingProduct = await _context.Products.FindAsync(id);

    if (existingProduct == null)
    {
        return null;
    }

    var categoryExists = await _context.Categories
        .AnyAsync(c => c.Id == product.CategoryId);

    if (!categoryExists)
    {
        return null;
    }

    existingProduct.Name = product.Name;
    existingProduct.Description = product.Description;
    existingProduct.Price = product.Price;
    existingProduct.StockQuantity = product.StockQuantity;
    existingProduct.CategoryId = product.CategoryId;

    await _context.SaveChangesAsync();

    return existingProduct;
}
public async Task<bool> DeleteProductAsync(int id)
{
    var product = await _context.Products.FindAsync(id);

    if (product == null)
    {
        return false;
    }

    var hasOrders = await _context.OrderItems
        .AnyAsync(item => item.ProductId == id);

    if (hasOrders)
    {
        return false;
    }

    var isInCart = await _context.CartItems
        .AnyAsync(item => item.ProductId == id);

    if (isInCart)
    {
        return false;
    }

    _context.Products.Remove(product);

    await _context.SaveChangesAsync();

    return true;
}
}

