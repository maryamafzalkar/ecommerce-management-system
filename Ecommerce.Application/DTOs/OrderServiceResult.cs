namespace Ecommerce.Application.DTOs;

public class OrderServiceResult<T>
{
    public bool IsSuccess { get; set; }

    public int StatusCode { get; set; }

    public string? ErrorMessage { get; set; }

    public T? Data { get; set; }

    public static OrderServiceResult<T> Success(T data)
    {
        return new OrderServiceResult<T>
        {
            IsSuccess = true,
            StatusCode = 200,
            Data = data
        };
    }

    public static OrderServiceResult<T> Failure(
        int statusCode,
        string errorMessage)
    {
        return new OrderServiceResult<T>
        {
            IsSuccess = false,
            StatusCode = statusCode,
            ErrorMessage = errorMessage
        };
    }
}
