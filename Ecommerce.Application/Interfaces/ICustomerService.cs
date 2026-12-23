


using Ecommerce.Application.DTOs;

namespace Ecommerce.Application.Interfaces;

public interface ICustomerService
{
    Task<IEnumerable<CustomerDto>> GetCustomersAsync();

    Task<CustomerDto> CreateCustomerAsync(CustomerDto customer);

    Task<CustomerDto?> UpdateCustomerAsync(int id, CustomerDto customer);

    Task<bool> DeleteCustomerAsync(int id);
}
