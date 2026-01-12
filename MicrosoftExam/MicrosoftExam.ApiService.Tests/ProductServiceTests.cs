using MicrosoftExam.ApiService.Services;

namespace MicrosoftExam.ApiService.Tests;

public class ProductServiceTests
{
    [Fact]
    public void GetAllProducts_ShouldReturn5Products()
    {
        var service = new ProductService();
        var products = service.GetAllProducts();

        Assert.Equal(5, products.Count);
    }

    [Fact]
    public void GetProductById_ShouldReturnCorrectProduct()
    {
        var service = new ProductService();
        var product = service.GetProductById(1);

        Assert.NotNull(product);
        Assert.Equal(1, product.Id);
        Assert.Equal("Ordinateur Portable", product.Name);
    }

    [Fact]
    public void GetProductById_ShouldReturnNull_WhenProductDoesNotExist()
    {
        var service = new ProductService();
        var product = service.GetProductById(999);

        Assert.Null(product);
    }

    [Fact]
    public void UpdateStock_ShouldDecreaseStock()
    {
        var service = new ProductService();
        var initialStock = service.GetProductById(1)!.Stock;

        service.UpdateStock(1, 5);

        var updatedStock = service.GetProductById(1)!.Stock;
        Assert.Equal(initialStock - 5, updatedStock);
    }
}
