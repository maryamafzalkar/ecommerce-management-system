
namespace Ecommerce.Application.DTOs;

public class CartItemsResponseDto
{
    public List<CartItemDto> Items { get; set; } = new();

    public decimal Total { get; set; }
}

public class CartItemDto
{
    public int Id { get; set; }

    public int CartId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}
