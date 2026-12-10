using Ecommerce.Api.Data;
using Ecommerce.Api.Models;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Services;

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
}