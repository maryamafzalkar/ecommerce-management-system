
using Xunit;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Ecommerce.Api.Controllers;
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Api.Tests.Controllers;

public class ProductsControllerTests
{
    // GET TESTS

    [Fact]
    public async Task GetProducts_ReturnsOk()
    {
        var mockService = new Mock<IProductService>();

        mockService
            .Setup(s => s.GetProductsAsync(null, null))
            .ReturnsAsync(new List<Product>());

        var controller = new ProductsController(
            mockService.Object);

        var result = await controller.GetProducts(null, null);

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetProducts_PassesSearchAndSortToService()
    {
        var mockService = new Mock<IProductService>();

        mockService
            .Setup(s => s.GetProductsAsync("Laptop", "price_asc"))
            .ReturnsAsync(new List<Product>());

        var controller = new ProductsController(
            mockService.Object);

        await controller.GetProducts("Laptop", "price_asc");

        mockService.Verify(
            s => s.GetProductsAsync("Laptop", "price_asc"),
            Times.Once);
    }

    [Fact]
    public async Task GetProducts_ReturnsEmptyList_WhenNoProductsExist()
    {
        var mockService = new Mock<IProductService>();

        mockService
            .Setup(s => s.GetProductsAsync(null, null))
            .ReturnsAsync(new List<Product>());

        var controller = new ProductsController(
            mockService.Object);

        var result = await controller.GetProducts(null, null);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        var products = Assert.IsAssignableFrom<IEnumerable<Product>>(
            okResult.Value);

        Assert.Empty(products);
    }

    [Fact]
    public async Task GetProducts_PassesSearchParameterToService()
    {
        var mockService = new Mock<IProductService>();

        mockService
            .Setup(s => s.GetProductsAsync("Laptop", null))
            .ReturnsAsync(new List<Product>());

        var controller = new ProductsController(
           mockService.Object);

        await controller.GetProducts("Laptop", null);

        mockService.Verify(
            s => s.GetProductsAsync("Laptop", null),
            Times.Once);
    }

    [Fact]
    public async Task GetProducts_PassesSortingParameterToService()
    {
        var mockService = new Mock<IProductService>();

        mockService
            .Setup(s => s.GetProductsAsync(null, "price_asc"))
            .ReturnsAsync(new List<Product>());

        var controller = new ProductsController(
            mockService.Object);

        await controller.GetProducts(null, "price_asc");

        mockService.Verify(
            s => s.GetProductsAsync(null, "price_asc"),
            Times.Once);
    }

    // CREATE TESTS

    [Fact]
    public async Task CreateProduct_ReturnsOk_WhenProductIsCreated()
    {
        var mockService = new Mock<IProductService>();

        var product = new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Gaming Laptop",
            Price = 1200,
            StockQuantity = 10,
            CategoryId = 1
        };

        mockService
            .Setup(s => s.CreateProductAsync(product))
            .ReturnsAsync(product);

        var controller = new ProductsController(
             mockService.Object);

        var result = await controller.CreateProduct(product);

        Assert.IsType<OkObjectResult>(result.Result);

        mockService.Verify(
            s => s.CreateProductAsync(product),
            Times.Once);
    }

    [Fact]
    public async Task CreateProduct_ReturnsBadRequest_WhenCategoryDoesNotExist()
    {
        var mockService = new Mock<IProductService>();

        var product = new Product
        {
            Name = "Laptop",
            Description = "Gaming Laptop",
            Price = 1200,
            StockQuantity = 10,
            CategoryId = 999
        };

        mockService
            .Setup(s => s.CreateProductAsync(product))
            .ReturnsAsync((Product?)null);

        var controller = new ProductsController(
         mockService.Object);

        var result = await controller.CreateProduct(product);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    // UPDATE TESTS

    [Fact]
    public async Task UpdateProduct_ReturnsOk_WhenProductIsUpdated()
    {
        var mockService = new Mock<IProductService>();

        var product = new Product
        {
            Id = 1,
            Name = "Updated Laptop",
            Description = "Updated Description",
            Price = 1500,
            StockQuantity = 5,
            CategoryId = 1
        };

        mockService
            .Setup(s => s.UpdateProductAsync(1, product))
            .ReturnsAsync(product);

        var controller = new ProductsController(
         mockService.Object);

        var result = await controller.UpdateProduct(1, product);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task UpdateProduct_ReturnsBadRequest_WhenIdsDoNotMatch()
    {
        var mockService = new Mock<IProductService>();

        var product = new Product
        {
            Id = 2,
            Name = "Laptop",
            Description = "Description",
            Price = 1200,
            StockQuantity = 10,
            CategoryId = 1
        };

        var controller = new ProductsController(

            mockService.Object);

        var result = await controller.UpdateProduct(1, product);

        Assert.IsType<BadRequestResult>(result);

        mockService.Verify(
            s => s.UpdateProductAsync(
                It.IsAny<int>(),
                It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateProduct_ReturnsNotFound_WhenProductDoesNotExist()
    {
        var mockService = new Mock<IProductService>();

        var product = new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Description",
            Price = 1200,
            StockQuantity = 10,
            CategoryId = 1
        };

        mockService
            .Setup(s => s.UpdateProductAsync(1, product))
            .ReturnsAsync((Product?)null);

        var controller = new ProductsController(
           mockService.Object);

        var result = await controller.UpdateProduct(1, product);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // DELETE TESTS

    [Fact]
    public async Task DeleteProduct_ReturnsNoContent_WhenDeleted()
    {
        var mockService = new Mock<IProductService>();

        mockService
            .Setup(s => s.DeleteProductAsync(1))
            .ReturnsAsync(true);

        var controller = new ProductsController(  mockService.Object);

        var result = await controller.DeleteProduct(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteProduct_ReturnsConflict_WhenProductCannotBeDeleted()
    {
        var mockService = new Mock<IProductService>();

        mockService
            .Setup(s => s.DeleteProductAsync(1))
            .ReturnsAsync(false);

        var controller = new ProductsController( mockService.Object);

        var result = await controller.DeleteProduct(1);

        Assert.IsType<ConflictObjectResult>(result);
    }
}
