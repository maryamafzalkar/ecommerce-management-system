
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Ecommerce.Application.Settings;



namespace Ecommerce.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly EcommerceDbContext _context;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        EcommerceDbContext context,
        IOptions<JwtSettings> jwtOptions)
    {
        _context = context;
        _jwtSettings = jwtOptions.Value;
    }

    public async Task<AuthServiceResult> RegisterAsync(
        string username,
        string password)
    {
        var existingUser = await _context.Users
            .AnyAsync(u => u.Username == username);

        if (existingUser)
        {
            return new AuthServiceResult
            {
                IsSuccess = false,
                StatusCode = 400,
                ErrorMessage = "Username already exists."
            };
        }

        var user = new User
        {
            Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = "Customer"
        };

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var customer = new Customer
            {
                UserId = user.Id
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return new AuthServiceResult
            {
                IsSuccess = true,
                StatusCode = 200
            };
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is Npgsql.PostgresException
            {
                SqlState: "23505",
                ConstraintName: "IX_Users_Username"
            })
        {
            await transaction.RollbackAsync();

            return new AuthServiceResult
            {
                IsSuccess = false,
                StatusCode = 400,
                ErrorMessage = "Username already exists."
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<AuthServiceResult> LoginAsync(
        string username,
        string password)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == username);

        if (user == null ||
            !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            return new AuthServiceResult
            {
                IsSuccess = false,
                StatusCode = 401,
                ErrorMessage = "Invalid username or password."
            };
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtSettings.Key));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(
                _jwtSettings.ExpirationHours),
            signingCredentials: credentials);

        return new AuthServiceResult
        {
            IsSuccess = true,
            StatusCode = 200,
            Token = new JwtSecurityTokenHandler().WriteToken(token)
        };
    }
}

