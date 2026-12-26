
using System.Collections.Generic;
using System.Text.Json;
using ApiProduct = Ecommerce.Api.Models.Product;
using DomainProduct = Ecommerce.Domain.Entities.Product;
using DomainCategory = Ecommerce.Domain.Entities.Category;
using Ecommerce.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace Ecommerce.Api.Tests.Integration;

public class ProductsApiTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly WebApplicationFactory<Program> _factory;

    public ProductsApiTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");

                builder.ConfigureAppConfiguration((context, config) =>
                {
                    config.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["Jwt:Key"] =
                                "Testing-Only-JWT-Key-12345678901234567890",
                                ["Jwt:Issuer"] = "Ecommerce.Test",
                                ["Jwt:Audience"] = "Ecommerce.Test.Client",
                                ["AdminSeed:Username"] = "ci-test-admin",
                                ["AdminSeed:Password"] =
                                "Testing-Only-Admin-Password-123!"
                        });
                });

                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<EcommerceDbContext>();
                    services.RemoveAll<DbContextOptions<EcommerceDbContext>>();

                    services.AddDbContext<EcommerceDbContext>(options =>
                        options.UseSqlite(_connection));
                });
            });
    }

    private async Task SeedProductsAsync()
    {
        using var scope = _factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<EcommerceDbContext>();

        await db.Database.EnsureCreatedAsync();

        if (await db.Products.AnyAsync())
            return;

        var category = new DomainCategory
        {
            Name = "Electronics"
        };

        db.Categories.Add(category);

        db.Products.AddRange(
            new DomainProduct
            {
                Name = "Laptop",
                Description = "Testing laptop",
                Price = 1200,
                StockQuantity = 10,
                Category = category
            },
            new DomainProduct
            {
                Name = "Desktop Computer",
                Description = "Testing desktop computer",
                Price = 1500,
                StockQuantity = 5,
                Category = category
            });

        await db.SaveChangesAsync();
    }

    public void Dispose()
    {
        _factory.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task GetProducts_ReturnsProductsJson()
    {
        await SeedProductsAsync();

        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/Products");
        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.IsSuccessStatusCode,
            $"HTTP {(int)response.StatusCode}: {body}");

        var products = JsonSerializer.Deserialize<List<ApiProduct>>(
            body,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        Assert.NotNull(products);
        Assert.NotEmpty(products);

        Assert.All(products, product =>
        {
            Assert.False(string.IsNullOrWhiteSpace(product.Name));
            Assert.True(product.Price > 0);
        });
    }

    [Fact]
    public async Task GetProducts_WithSearch_ReturnsMatchingProducts()
    {
        await SeedProductsAsync();

        var client = _factory.CreateClient();

        var response = await client.GetAsync(
            "/api/Products?search=Laptop");

        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.IsSuccessStatusCode,
            $"HTTP {(int)response.StatusCode}: {body}");

        var products = JsonSerializer.Deserialize<List<ApiProduct>>(
            body,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        Assert.NotNull(products);

        Assert.All(products, product =>
        {
            Assert.Contains(
                "Laptop",
                product.Name,
                StringComparison.OrdinalIgnoreCase);
        });
    }
}
