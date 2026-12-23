using Ecommerce.Application.Settings;
using Ecommerce.Infrastructure.Data;
using Ecommerce.Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Xunit;

namespace Ecommerce.Api.Tests.Services;

public class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_CreatesUserAndCustomer_WhenRegistrationIsSuccessful()
    {
        // Arrange
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options =
            new DbContextOptionsBuilder<EcommerceDbContext>()
                .UseSqlite(connection)
                .Options;

        await using var context = new EcommerceDbContext(options);

        await context.Database.EnsureCreatedAsync();

        var jwtSettings = Options.Create(new JwtSettings
        {
            Key = "ThisIsATestSecretKey12345678901234567890",
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            ExpirationHours = 1
        });

        var service = new AuthService(context, jwtSettings);

        // Act
        var result = await service.RegisterAsync(
            "testuser",
            "Password123!");

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(200, result.StatusCode);

        var user = await context.Users
            .SingleAsync(u => u.Username == "testuser");

        Assert.Equal("Customer", user.Role);

        Assert.True(
            BCrypt.Net.BCrypt.Verify(
                "Password123!",
                user.PasswordHash));

        var customer = await context.Customers
            .SingleAsync(c => c.UserId == user.Id);

        Assert.Equal(user.Id, customer.UserId);
    }
    [Fact]
public async Task RegisterAsync_ReturnsBadRequest_WhenUsernameAlreadyExists()
{
    await using var connection =
        new SqliteConnection("Data Source=:memory:");

    await connection.OpenAsync();

    var options = new DbContextOptionsBuilder<EcommerceDbContext>()
        .UseSqlite(connection)
        .Options;

    await using var context = new EcommerceDbContext(options);
    await context.Database.EnsureCreatedAsync();

    var existingUser = new Ecommerce.Domain.Entities.User
    {
        Username = "testuser",
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
        Role = "Customer"
    };

    context.Users.Add(existingUser);
    await context.SaveChangesAsync();

    var jwtSettings = Options.Create(new JwtSettings
    {
        Key = "ThisIsATestSecretKey12345678901234567890",
        Issuer = "TestIssuer",
        Audience = "TestAudience",
        ExpirationHours = 1
    });

    var service = new AuthService(context, jwtSettings);

    var result = await service.RegisterAsync(
        "testuser",
        "AnotherPassword123!");

    Assert.False(result.IsSuccess);
    Assert.Equal(400, result.StatusCode);
    Assert.Equal("Username already exists.", result.ErrorMessage);

    Assert.Equal(1, await context.Users.CountAsync());
}
[Fact]
public async Task LoginAsync_ReturnsToken_WhenCredentialsAreCorrect()
{
    await using var connection =
        new SqliteConnection("Data Source=:memory:");

    await connection.OpenAsync();

    var options = new DbContextOptionsBuilder<EcommerceDbContext>()
        .UseSqlite(connection)
        .Options;

    await using var context = new EcommerceDbContext(options);
    await context.Database.EnsureCreatedAsync();

    var user = new Ecommerce.Domain.Entities.User
    {
        Username = "testuser",
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
        Role = "Customer"
    };

    context.Users.Add(user);
    await context.SaveChangesAsync();

    var jwtSettings = Options.Create(new JwtSettings
    {
        Key = "ThisIsATestSecretKey12345678901234567890",
        Issuer = "TestIssuer",
        Audience = "TestAudience",
        ExpirationHours = 1
    });

    var service = new AuthService(context, jwtSettings);

    var result = await service.LoginAsync(
        "testuser",
        "Password123!");

    Assert.True(result.IsSuccess);
    Assert.Equal(200, result.StatusCode);
    Assert.False(string.IsNullOrWhiteSpace(result.Token));

    var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
    var token = handler.ReadJwtToken(result.Token);

    Assert.Equal("testuser", token.Claims
        .First(c => c.Type == System.Security.Claims.ClaimTypes.Name).Value);
}
[Fact]
public async Task LoginAsync_ReturnsUnauthorized_WhenPasswordIsIncorrect()
{
    await using var connection =
        new SqliteConnection("Data Source=:memory:");

    await connection.OpenAsync();

    var options = new DbContextOptionsBuilder<EcommerceDbContext>()
        .UseSqlite(connection)
        .Options;

    await using var context = new EcommerceDbContext(options);
    await context.Database.EnsureCreatedAsync();

    var user = new Ecommerce.Domain.Entities.User
    {
        Username = "testuser",
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
        Role = "Customer"
    };

    context.Users.Add(user);
    await context.SaveChangesAsync();

    var jwtSettings = Options.Create(new JwtSettings
    {
        Key = "ThisIsATestSecretKey12345678901234567890",
        Issuer = "TestIssuer",
        Audience = "TestAudience",
        ExpirationHours = 1
    });

    var service = new AuthService(context, jwtSettings);

    var result = await service.LoginAsync(
        "testuser",
        "WrongPassword123!");

    Assert.False(result.IsSuccess);
    Assert.Equal(401, result.StatusCode);
    Assert.Equal("Invalid username or password.", result.ErrorMessage);
    Assert.Null(result.Token);
}
[Fact]
public async Task LoginAsync_ReturnsUnauthorized_WhenUsernameDoesNotExist()
{
    await using var connection =
        new SqliteConnection("Data Source=:memory:");

    await connection.OpenAsync();

    var options = new DbContextOptionsBuilder<EcommerceDbContext>()
        .UseSqlite(connection)
        .Options;

    await using var context = new EcommerceDbContext(options);
    await context.Database.EnsureCreatedAsync();

    var jwtSettings = Options.Create(new JwtSettings
    {
        Key = "ThisIsATestSecretKey12345678901234567890",
        Issuer = "TestIssuer",
        Audience = "TestAudience",
        ExpirationHours = 1
    });

    var service = new AuthService(context, jwtSettings);

    var result = await service.LoginAsync(
        "unknownuser",
        "Password123!");

    Assert.False(result.IsSuccess);
    Assert.Equal(401, result.StatusCode);
    Assert.Equal("Invalid username or password.", result.ErrorMessage);
    Assert.Null(result.Token);
}
}
