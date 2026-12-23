
using Ecommerce.Application.DTOs;

namespace Ecommerce.Application.Interfaces;

public interface IOrderItemsService
{
    Task<IEnumerable<OrderItemAdminDto>> GetOrderItemsAsync();
}
