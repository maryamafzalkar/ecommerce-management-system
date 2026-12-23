
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using Ecommerce.Api.Models;
using System.Text.Json;

namespace Ecommerce.Api.Tests.Integration;

public class ProductsApiTests
{
    private readonly WebApplicationFactory<Program> _factory;

    public ProductsApiTests()
    {
        _factory = new WebApplicationFactory<Program>();
    }

    [Fact]
    public async Task GetProducts_ReturnsProductsJson()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/Products");
        var body = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.True(
            response.IsSuccessStatusCode,
            $"HTTP {(int)response.StatusCode}: {body}");

        Assert.True(
            response.Content.Headers.ContentType?.MediaType == "application/json",
            $"Unexpected response: {body}");

        var products = JsonSerializer.Deserialize<List<Product>>(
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
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync(
            "/api/Products?search=Laptop");

        var body = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.True(
            response.IsSuccessStatusCode,
            $"HTTP {(int)response.StatusCode}: {body}");

        Assert.True(
            response.Content.Headers.ContentType?.MediaType == "application/json",
            $"Unexpected response: {body}");

        var products = JsonSerializer.Deserialize<List<Product>>(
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
