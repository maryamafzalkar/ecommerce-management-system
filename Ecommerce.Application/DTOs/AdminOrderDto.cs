
namespace Ecommerce.Application.DTOs;

public class AdminOrderDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;

    public List<OrderItemDto> Items { get; set; } = new();
}
