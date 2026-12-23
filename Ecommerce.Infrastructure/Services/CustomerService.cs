
using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Services;

public class CustomerService : ICustomerService
{
    private readonly EcommerceDbContext _context;

    public CustomerService(EcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CustomerDto>> GetCustomersAsync()
    {
        return await _context.Customers
            .AsNoTracking()
            .Include(c => c.User)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                Phone = c.Phone,
                Address = c.Address,
                UserId = c.UserId,
                Username = c.User != null ? c.User.Username : null
            })
            .ToListAsync();
    }

    public async Task<CustomerDto> CreateCustomerAsync(CustomerDto customer)
    {
        var entity = new Customer
        {
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email,
            Phone = customer.Phone,
            Address = customer.Address,
            UserId = customer.UserId
        };

        _context.Customers.Add(entity);
        await _context.SaveChangesAsync();

        return new CustomerDto
        {
            Id = entity.Id,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            Email = entity.Email,
            Phone = entity.Phone,
            Address = entity.Address,
            UserId = entity.UserId
        };
    }

    public async Task<CustomerDto?> UpdateCustomerAsync(
        int id,
        CustomerDto customer)
    {
        var entity = await _context.Customers.FindAsync(id);

        if (entity == null)
        {
            return null;
        }

        entity.FirstName = customer.FirstName;
        entity.LastName = customer.LastName;
        entity.Email = customer.Email;
        entity.Phone = customer.Phone;
        entity.Address = customer.Address;

        await _context.SaveChangesAsync();

        return new CustomerDto
        {
            Id = entity.Id,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            Email = entity.Email,
            Phone = entity.Phone,
            Address = entity.Address,
            UserId = entity.UserId
        };
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id);

        if (customer == null)
        {
            return false;
        }

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();

        return true;
    }
}
