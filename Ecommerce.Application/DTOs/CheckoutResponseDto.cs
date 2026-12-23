namespace Ecommerce.Application.DTOs;

public class CheckoutResponseDto
{
    public int OrderId { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}
