
using Xunit;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Ecommerce.Api.Controllers;
using Ecommerce.Api.Models;
using Ecommerce.Api.Services.Interfaces;

namespace Ecommerce.Api.Tests.Controllers;

public class ProductsControllerTests
{
    [Fact]
    public async Task GetProducts_ReturnsOk()
    {
        // Arrange
        var mockService = new Mock<IProductService>();

        mockService
            .Setup(s => s.GetProductsAsync(null, null))
            .ReturnsAsync(new List<Product>());

        var controller = new ProductsController(
            null!,
            mockService.Object
        );

        // Act
        var result = await controller.GetProducts(null, null);

        // Assert
        Assert.IsType<OkObjectResult>(result.Result);
    }
    [Fact]
public async Task GetProducts_PassesSearchAndSortToService()
{
    // Arrange
    var mockService = new Mock<IProductService>();

    mockService
        .Setup(s => s.GetProductsAsync("Laptop", "price_asc"))
        .ReturnsAsync(new List<Product>());

    var controller = new ProductsController(
        null!,
        mockService.Object
    );

    // Act
    await controller.GetProducts("Laptop", "price_asc");

    // Assert
    mockService.Verify(
        s => s.GetProductsAsync("Laptop", "price_asc"),
        Times.Once
    );
}

[Fact]
public async Task GetProducts_ReturnsEmptyList_WhenNoProductsExist()
{
    // Arrange
    var mockService = new Mock<IProductService>();

    mockService
        .Setup(s => s.GetProductsAsync(null, null))
        .ReturnsAsync(new List<Product>());

    var controller = new ProductsController(
        null!,
        mockService.Object
    );

    // Act
    var result = await controller.GetProducts(null, null);

    // Assert
    var okResult = Assert.IsType<OkObjectResult>(result.Result);

    var products = Assert.IsAssignableFrom<IEnumerable<Product>>(
        okResult.Value
    );

    Assert.Empty(products);
}

[Fact]
public async Task GetProducts_PassesSearchParameterToService()
{
    // Arrange
    var mockService = new Mock<IProductService>();

    mockService
        .Setup(s => s.GetProductsAsync("Laptop", null))
        .ReturnsAsync(new List<Product>());

    var controller = new ProductsController(
        null!,
        mockService.Object
    );

    // Act
    await controller.GetProducts("Laptop", null);

    // Assert
    mockService.Verify(
        s => s.GetProductsAsync("Laptop", null),
        Times.Once
    );
}

[Fact]
public async Task GetProducts_PassesSortingParameterToService()
{
    // Arrange
    var mockService = new Mock<IProductService>();

    mockService
        .Setup(s => s.GetProductsAsync(null, "price_asc"))
        .ReturnsAsync(new List<Product>());

    var controller = new ProductsController(
        null!,
        mockService.Object
    );

    // Act
    await controller.GetProducts(null, "price_asc");

    // Assert
    mockService.Verify(
        s => s.GetProductsAsync(null, "price_asc"),
        Times.Once
    );
}

}
