
using Ecommerce.Application.DTOs;

namespace Ecommerce.Application.Interfaces;

public interface IOrderService
{
    Task<IEnumerable<OrderDto>> GetOrdersAsync(int userId);

    Task<OrderServiceResult<CheckoutResponseDto>> CheckoutAsync(
        int userId,
        Guid requestId);

    Task<IEnumerable<AdminOrderDto>> GetAllOrdersAsync();

    Task<OrderServiceResult<AdminOrderDto>> UpdateOrderStatusAsync(
        int orderId,
        string requestedStatus);
}
