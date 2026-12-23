
namespace Ecommerce.Application.Interfaces;

public interface IAuthService
{
    Task<AuthServiceResult> RegisterAsync(
        string username,
        string password);

    Task<AuthServiceResult> LoginAsync(
        string username,
        string password);
}

public class AuthServiceResult
{
    public bool IsSuccess { get; set; }
    public int StatusCode { get; set; }
    public string? ErrorMessage { get; set; }
    public string? Token { get; set; }
}

