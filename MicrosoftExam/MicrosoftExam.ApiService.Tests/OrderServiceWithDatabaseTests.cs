using Microsoft.EntityFrameworkCore;
using MicrosoftExam.ApiService.Data;
using MicrosoftExam.ApiService.Models;
using MicrosoftExam.ApiService.Services;

namespace MicrosoftExam.ApiService.Tests;

public class OrderServiceWithDatabaseTests
{
    private ECommerceDbContext CreateDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new ECommerceDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    [Fact]
    public void ProcessOrder_WithDatabaseService_ShouldSucceed()
    {
        using var context = CreateDbContext("OrderWithDb_Simple_Test");
        var productService = new DatabaseProductService(context);
        var orderService = new OrderService(productService);

        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 1, Quantity = 2 }
            }
        };

        var (response, errors) = orderService.ProcessOrder(request);

        Assert.NotNull(response);
        Assert.Null(errors);
        Assert.Single(response.Products);
    }

    [Fact]
    public void ProcessOrder_WithDatabaseService_ShouldUpdateStock()
    {
        using var context = CreateDbContext("OrderWithDb_Stock_Test");
        var productService = new DatabaseProductService(context);
        var orderService = new OrderService(productService);

        var initialStock = productService.GetProductById(1)!.Stock;

        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 1, Quantity = 3 }
            }
        };

        var (response, errors) = orderService.ProcessOrder(request);

        Assert.NotNull(response);
        Assert.Null(errors);

        var updatedStock = productService.GetProductById(1)!.Stock;
        Assert.Equal(initialStock - 3, updatedStock);
    }

    [Fact]
    public void ProcessOrder_WithDatabaseService_ShouldApplyPromoCode()
    {
        using var context = CreateDbContext("OrderWithDb_Promo_Test");
        var productService = new DatabaseProductService(context);
        var orderService = new OrderService(productService);

        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 2, Quantity = 2 }
            },
            PromoCode = "DISCOUNT20"
        };

        var (response, errors) = orderService.ProcessOrder(request);

        Assert.NotNull(response);
        Assert.Null(errors);
        Assert.Single(response.Discounts);
        Assert.Equal("promo", response.Discounts[0].Type);
    }
}
