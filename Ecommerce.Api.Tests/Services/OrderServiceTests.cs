using Ecommerce.Infrastructure.Data;
using Ecommerce.Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Api.Tests.Services;

public class OrderServiceTests
{
    [Fact]
    public async Task GetOrdersAsync_ReturnsEmptyList_WhenUserHasNoOrders()
    {
        // Arrange
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<EcommerceDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new EcommerceDbContext(options);

        await context.Database.EnsureCreatedAsync();

        var service = new OrderService(context);

        // Act
        var result = await service.GetOrdersAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }
    [Fact]
public async Task GetOrdersAsync_ReturnsOnlyOrdersBelongingToUser()
{
    await using var connection =
        new SqliteConnection("Data Source=:memory:");

    await connection.OpenAsync();

    var options = new DbContextOptionsBuilder<EcommerceDbContext>()
        .UseSqlite(connection)
        .Options;

    await using var context = new EcommerceDbContext(options);

    await context.Database.EnsureCreatedAsync();

    // Arrange
    var user = new Ecommerce.Domain.Entities.User
    {
        Username = "customer1",
        PasswordHash = "hashed-password",
        Role = "Customer"
    };

    context.Users.Add(user);
    await context.SaveChangesAsync();

    var customer = new Ecommerce.Domain.Entities.Customer
    {
        FirstName = "Test",
        LastName = "Customer",
        Email = "test@example.com",
        UserId = user.Id
    };

    context.Customers.Add(customer);
    await context.SaveChangesAsync();

    context.Orders.Add(new Ecommerce.Domain.Entities.Order
    {
        CustomerId = customer.Id,
        OrderDate = DateTime.UtcNow,
        TotalAmount = 100,
        Status = "Pending"
    });

    await context.SaveChangesAsync();

    var service = new OrderService(context);

    // Act
    var result = await service.GetOrdersAsync(user.Id);

    // Assert
    var order = Assert.Single(result);
    Assert.Equal(100, order.TotalAmount);
    Assert.Equal("Pending", order.Status);
}
[Fact]
public async Task GetOrdersAsync_ReturnsCorrectOrderItems()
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
        Username = "customer2",
        PasswordHash = "hashed-password",
        Role = "Customer"
    };

    context.Users.Add(user);
    await context.SaveChangesAsync();

    var customer = new Ecommerce.Domain.Entities.Customer
    {
        FirstName = "Test",
        LastName = "Customer",
        Email = "customer2@example.com",
        UserId = user.Id
    };

    context.Customers.Add(customer);
    await context.SaveChangesAsync();

    var category = new Ecommerce.Domain.Entities.Category
    {
        Name = "Electronics"
    };

    context.Categories.Add(category);
    await context.SaveChangesAsync();

    var product = new Ecommerce.Domain.Entities.Product
    {
        Name = "Laptop",
        Description = "Test laptop",
        Price = 1000,
        StockQuantity = 10,
        CategoryId = category.Id
    };

    context.Products.Add(product);
    await context.SaveChangesAsync();

    var order = new Ecommerce.Domain.Entities.Order
    {
        CustomerId = customer.Id,
        OrderDate = DateTime.UtcNow,
        TotalAmount = 2000,
        Status = "Pending"
    };

    order.OrderItems.Add(new Ecommerce.Domain.Entities.OrderItem
    {
        ProductId = product.Id,
        Quantity = 2,
        UnitPrice = 1000
    });

    context.Orders.Add(order);
    await context.SaveChangesAsync();

    var service = new OrderService(context);

    var result = await service.GetOrdersAsync(user.Id);

    var returnedOrder = Assert.Single(result);
    var item = Assert.Single(returnedOrder.Items);

    Assert.Equal("Laptop", item.ProductName);
    Assert.Equal(2, item.Quantity);
    Assert.Equal(1000, item.UnitPrice);
    Assert.Equal(product.Id, item.ProductId);
}
[Fact]
public async Task CheckoutAsync_CreatesOrderAndReducesProductStock()
{
    // Arrange
    await using var connection =
        new SqliteConnection("Data Source=:memory:");

    await connection.OpenAsync();

    var options = new DbContextOptionsBuilder<EcommerceDbContext>()
        .UseSqlite(connection)
        .Options;

    await using var context = new EcommerceDbContext(options);

    await context.Database.EnsureCreatedAsync();

    var user = new User
    {
        Username = "checkoutuser",
        PasswordHash = "hashed-password",
        Role = "Customer"
    };

    context.Users.Add(user);
    await context.SaveChangesAsync();

    var customer = new Customer
    {
        FirstName = "Test",
        LastName = "Customer",
        Email = "checkout@example.com",
        UserId = user.Id
    };

    context.Customers.Add(customer);
    await context.SaveChangesAsync();

    var category = new Category
    {
        Name = "Electronics"
    };

    context.Categories.Add(category);
    await context.SaveChangesAsync();

    var product = new Product
    {
        Name = "Laptop",
        Description = "Test laptop",
        Price = 1000,
        StockQuantity = 10,
        CategoryId = category.Id
    };

    context.Products.Add(product);
    await context.SaveChangesAsync();

    var cart = new Cart
    {
        CustomerId = customer.Id
    };

    context.Carts.Add(cart);
    await context.SaveChangesAsync();

    context.CartItems.Add(new CartItem
    {
        CartId = cart.Id,
        ProductId = product.Id,
        Quantity = 2,
        UnitPrice = 1000
    });

    await context.SaveChangesAsync();

    var service = new OrderService(context);
    var requestId = Guid.NewGuid();

    // Act
    var result = await service.CheckoutAsync(user.Id, requestId);

    // Assert
    Assert.True(result.IsSuccess);
    Assert.NotNull(result.Data);

    Assert.Equal(2000, result.Data.TotalAmount);
    Assert.Equal("Pending", result.Data.Status);

   await context.Entry(product).ReloadAsync();

Assert.Equal(8, product.StockQuantity);
    Assert.Empty(await context.CartItems.ToListAsync());

    Assert.Equal(1, await context.Orders.CountAsync());
}
[Fact]
public async Task CheckoutAsync_ReturnsConflict_WhenStockIsInsufficient()
{
    // Arrange
    await using var connection =
        new SqliteConnection("Data Source=:memory:");

    await connection.OpenAsync();

    var options = new DbContextOptionsBuilder<EcommerceDbContext>()
        .UseSqlite(connection)
        .Options;

    await using var context = new EcommerceDbContext(options);
    await context.Database.EnsureCreatedAsync();

    var user = new User
    {
        Username = "stockuser",
        PasswordHash = "hashed-password",
        Role = "Customer"
    };

    context.Users.Add(user);
    await context.SaveChangesAsync();

    var customer = new Customer
    {
        FirstName = "Test",
        LastName = "Customer",
        Email = "stock@example.com",
        UserId = user.Id
    };

    context.Customers.Add(customer);
    await context.SaveChangesAsync();

    var category = new Category { Name = "Electronics" };
    context.Categories.Add(category);
    await context.SaveChangesAsync();

    var product = new Product
    {
        Name = "Laptop",
        Description = "Test laptop",
        Price = 1000,
        StockQuantity = 1,
        CategoryId = category.Id
    };

    context.Products.Add(product);
    await context.SaveChangesAsync();

    var cart = new Cart { CustomerId = customer.Id };
    context.Carts.Add(cart);
    await context.SaveChangesAsync();

    context.CartItems.Add(new CartItem
    {
        CartId = cart.Id,
        ProductId = product.Id,
        Quantity = 2,
        UnitPrice = 1000
    });

    await context.SaveChangesAsync();

    var service = new OrderService(context);

    // Act
    var result = await service.CheckoutAsync(user.Id, Guid.NewGuid());

    // Assert
    Assert.False(result.IsSuccess);
    Assert.Equal(409, result.StatusCode);
    Assert.Contains("Not enough stock", result.ErrorMessage);

    await context.Entry(product).ReloadAsync();

    Assert.Equal(1, product.StockQuantity);
    Assert.Equal(0, await context.Orders.CountAsync());
    Assert.Equal(1, await context.CartItems.CountAsync());
}
[Fact]
public async Task CheckoutAsync_DoesNotCreateDuplicateOrder_WhenSameRequestIdIsUsed()
{
    await using var connection =
        new SqliteConnection("Data Source=:memory:");

    await connection.OpenAsync();

    var options = new DbContextOptionsBuilder<EcommerceDbContext>()
        .UseSqlite(connection)
        .Options;

    await using var context = new EcommerceDbContext(options);
    await context.Database.EnsureCreatedAsync();

    var user = new User
    {
        Username = "duplicateuser",
        PasswordHash = "hashed-password",
        Role = "Customer"
    };

    context.Users.Add(user);
    await context.SaveChangesAsync();

    var customer = new Customer
    {
        FirstName = "Test",
        LastName = "Customer",
        Email = "duplicate@example.com",
        UserId = user.Id
    };

    context.Customers.Add(customer);
    await context.SaveChangesAsync();

    var category = new Category { Name = "Electronics" };
    context.Categories.Add(category);
    await context.SaveChangesAsync();

    var product = new Product
    {
        Name = "Laptop",
        Description = "Test laptop",
        Price = 1000,
        StockQuantity = 10,
        CategoryId = category.Id
    };

    context.Products.Add(product);
    await context.SaveChangesAsync();

    var cart = new Cart { CustomerId = customer.Id };
    context.Carts.Add(cart);
    await context.SaveChangesAsync();

    context.CartItems.Add(new CartItem
    {
        CartId = cart.Id,
        ProductId = product.Id,
        Quantity = 2,
        UnitPrice = 1000
    });

    await context.SaveChangesAsync();

    var service = new OrderService(context);
    var requestId = Guid.NewGuid();

    // First checkout
    var firstResult = await service.CheckoutAsync(user.Id, requestId);

    // Second checkout with the same request ID
    var secondResult = await service.CheckoutAsync(user.Id, requestId);

    Assert.True(firstResult.IsSuccess);
    Assert.True(secondResult.IsSuccess);

    Assert.Equal(
        firstResult.Data!.OrderId,
        secondResult.Data!.OrderId);

    Assert.Equal(1, await context.Orders.CountAsync());

    await context.Entry(product).ReloadAsync();

    Assert.Equal(8, product.StockQuantity);
}
[Fact]
public async Task CheckoutAsync_RollsBackPreviousStockChanges_WhenLaterProductHasInsufficientStock()
{
    // Arrange
    await using var connection =
        new SqliteConnection("Data Source=:memory:");

    await connection.OpenAsync();

    var options = new DbContextOptionsBuilder<EcommerceDbContext>()
        .UseSqlite(connection)
        .Options;

    await using var context = new EcommerceDbContext(options);
    await context.Database.EnsureCreatedAsync();

    var user = new User
    {
        Username = "rollbackuser",
        PasswordHash = "hashed-password",
        Role = "Customer"
    };

    context.Users.Add(user);
    await context.SaveChangesAsync();

    var customer = new Customer
    {
        FirstName = "Test",
        LastName = "Customer",
        Email = "rollback@example.com",
        UserId = user.Id
    };

    context.Customers.Add(customer);
    await context.SaveChangesAsync();

    var category = new Category { Name = "Electronics" };
    context.Categories.Add(category);
    await context.SaveChangesAsync();

    var laptop = new Product
    {
        Name = "Laptop",
        Description = "Test laptop",
        Price = 1000,
        StockQuantity = 10,
        CategoryId = category.Id
    };

    var phone = new Product
    {
        Name = "Phone",
        Description = "Test phone",
        Price = 500,
        StockQuantity = 1,
        CategoryId = category.Id
    };

    context.Products.AddRange(laptop, phone);
    await context.SaveChangesAsync();

    var cart = new Cart { CustomerId = customer.Id };
    context.Carts.Add(cart);
    await context.SaveChangesAsync();

    context.CartItems.AddRange(
        new CartItem
        {
            CartId = cart.Id,
            ProductId = laptop.Id,
            Quantity = 2,
            UnitPrice = 1000
        },
        new CartItem
        {
            CartId = cart.Id,
            ProductId = phone.Id,
            Quantity = 3,
            UnitPrice = 500
        });

    await context.SaveChangesAsync();

    var service = new OrderService(context);

    // Act
    var result = await service.CheckoutAsync(user.Id, Guid.NewGuid());

    // Assert
    Assert.False(result.IsSuccess);
    Assert.Equal(409, result.StatusCode);

    await context.Entry(laptop).ReloadAsync();
    await context.Entry(phone).ReloadAsync();

    Assert.Equal(10, laptop.StockQuantity);
    Assert.Equal(1, phone.StockQuantity);

    Assert.Equal(0, await context.Orders.CountAsync());
    Assert.Equal(2, await context.CartItems.CountAsync());
}

}
