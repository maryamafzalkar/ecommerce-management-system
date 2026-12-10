using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using System.Net.Http.Json;
using Ecommerce.Api.Models;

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

    var products = await response.Content
    .ReadFromJsonAsync<List<Product>>();

    // Assert
    response.EnsureSuccessStatusCode();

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

    var products = await response.Content
        .ReadFromJsonAsync<List<Product>>();

    // Assert
    response.EnsureSuccessStatusCode();
    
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

