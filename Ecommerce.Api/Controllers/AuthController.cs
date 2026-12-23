
using Ecommerce.Api.Models;
using Ecommerce.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(
            request.Username,
            request.Password);

        if (!result.IsSuccess)
        {
            return StatusCode(result.StatusCode, result.ErrorMessage);
        }

        return Ok(new
        {
            message = "User registered successfully."
        });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _authService.LoginAsync(
            request.Username,
            request.Password);

        if (!result.IsSuccess)
        {
            return StatusCode(result.StatusCode, result.ErrorMessage);
        }

        return Ok(new
        {
            token = result.Token
        });
    }
}
