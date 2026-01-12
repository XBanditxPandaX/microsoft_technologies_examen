using Microsoft.EntityFrameworkCore;
using MicrosoftExam.ApiService.Data;
using MicrosoftExam.ApiService.Services;

namespace MicrosoftExam.ApiService.Tests;

public class DatabaseProductServiceTests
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
    public void GetAllProducts_ShouldReturn5Products()
    {
        using var context = CreateDbContext("GetAllProducts_Test");
        var service = new DatabaseProductService(context);

        var products = service.GetAllProducts();

        Assert.Equal(5, products.Count);
    }

    [Fact]
    public void GetProductById_ShouldReturnCorrectProduct()
    {
        using var context = CreateDbContext("GetProductById_Test");
        var service = new DatabaseProductService(context);

        var product = service.GetProductById(1);

        Assert.NotNull(product);
        Assert.Equal(1, product.Id);
        Assert.Equal("Ordinateur Portable", product.Name);
        Assert.Equal(899.99m, product.Price);
    }

    [Fact]
    public void GetProductById_ShouldReturnNull_WhenProductDoesNotExist()
    {
        using var context = CreateDbContext("GetProductById_NotFound_Test");
        var service = new DatabaseProductService(context);

        var product = service.GetProductById(999);

        Assert.Null(product);
    }

    [Fact]
    public void UpdateStock_ShouldDecreaseStock()
    {
        using var context = CreateDbContext("UpdateStock_Test");
        var service = new DatabaseProductService(context);

        var initialStock = service.GetProductById(1)!.Stock;
        service.UpdateStock(1, 5);

        var updatedStock = service.GetProductById(1)!.Stock;
        Assert.Equal(initialStock - 5, updatedStock);
    }

    [Fact]
    public void GetPromoCodeValue_ShouldReturnCorrectValue_WhenCodeExists()
    {
        using var context = CreateDbContext("GetPromoCode_Valid_Test");
        var service = new DatabaseProductService(context);

        var value = service.GetPromoCodeValue("DISCOUNT20");

        Assert.NotNull(value);
        Assert.Equal(0.20m, value.Value);
    }

    [Fact]
    public void GetPromoCodeValue_ShouldReturnNull_WhenCodeDoesNotExist()
    {
        using var context = CreateDbContext("GetPromoCode_Invalid_Test");
        var service = new DatabaseProductService(context);

        var value = service.GetPromoCodeValue("INVALID");

        Assert.Null(value);
    }

    [Fact]
    public void GetPromoCodeValue_ShouldBeCaseInsensitive()
    {
        using var context = CreateDbContext("GetPromoCode_CaseInsensitive_Test");
        var service = new DatabaseProductService(context);

        var valueLower = service.GetPromoCodeValue("discount20");
        var valueUpper = service.GetPromoCodeValue("DISCOUNT20");
        var valueMixed = service.GetPromoCodeValue("DiScOuNt20");

        Assert.NotNull(valueLower);
        Assert.NotNull(valueUpper);
        Assert.NotNull(valueMixed);
        Assert.Equal(0.20m, valueLower.Value);
        Assert.Equal(0.20m, valueUpper.Value);
        Assert.Equal(0.20m, valueMixed.Value);
    }
}
