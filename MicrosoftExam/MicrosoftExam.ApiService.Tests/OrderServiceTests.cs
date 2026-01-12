using MicrosoftExam.ApiService.Models;
using MicrosoftExam.ApiService.Services;

namespace MicrosoftExam.ApiService.Tests;

public class OrderServiceTests
{
    private OrderService CreateOrderService()
    {
        var productService = new ProductService();
        return new OrderService(productService);
    }

    [Fact]
    public void ProcessOrder_SimpleOrder_ShouldSucceed()
    {
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 1, Quantity = 2 }
            }
        };

        var (response, errors) = service.ProcessOrder(request);

        Assert.NotNull(response);
        Assert.Null(errors);
        Assert.Single(response.Products);
        Assert.Single(response.Discounts);
        Assert.Equal("order", response.Discounts[0].Type);
        Assert.Equal(1709.98m, response.Total);
    }

    [Fact]
    public void ProcessOrder_WithQuantityOver5_ShouldApply10PercentDiscount()
    {
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 2, Quantity = 6 }
            }
        };

        var (response, errors) = service.ProcessOrder(request);

        Assert.NotNull(response);
        Assert.Null(errors);
        Assert.Single(response.Discounts);
        Assert.Equal("order", response.Discounts[0].Type);
        Assert.Equal(153.85m, response.Total);
    }

    [Fact]
    public void ProcessOrder_WithTotalOver100_ShouldApply5PercentOrderDiscount()
    {
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 4, Quantity = 1 }
            }
        };

        var (response, errors) = service.ProcessOrder(request);

        Assert.NotNull(response);
        Assert.Null(errors);
        Assert.Single(response.Discounts);
        Assert.Equal("order", response.Discounts[0].Type);
        Assert.Equal(17.50m, Math.Round(response.Discounts[0].Value, 2));
        Assert.Equal(332.49m, response.Total);
    }

    [Fact]
    public void ProcessOrder_WithValidPromoCode_ShouldApplyPromoDiscount()
    {
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 2, Quantity = 2 }
            },
            PromoCode = "DISCOUNT20"
        };

        var (response, errors) = service.ProcessOrder(request);

        Assert.NotNull(response);
        Assert.Null(errors);
        Assert.Single(response.Discounts);
        Assert.Equal("promo", response.Discounts[0].Type);
        Assert.Equal(12.00m, Math.Round(response.Discounts[0].Value, 2));
        Assert.Equal(47.98m, response.Total);
    }

    [Fact]
    public void ProcessOrder_WithInvalidPromoCode_ShouldReturnError()
    {
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 2, Quantity = 2 }
            },
            PromoCode = "INVALID"
        };

        var (response, errors) = service.ProcessOrder(request);

        Assert.Null(response);
        Assert.NotNull(errors);
        Assert.Contains("Le code promo est invalide", errors.Errors);
    }

    [Fact]
    public void ProcessOrder_PromoCodeWithOrderUnder50_ShouldReturnError()
    {
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 2, Quantity = 1 }
            },
            PromoCode = "DISCOUNT10"
        };

        var (response, errors) = service.ProcessOrder(request);

        Assert.Null(response);
        Assert.NotNull(errors);
        Assert.Contains("Les codes promos ne sont valables qu'a partir de 50euros d achat", errors.Errors);
    }

    [Fact]
    public void ProcessOrder_WithOrderOver100AndPromoCode_ShouldApplyBothDiscountsAdditively()
    {
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 1, Quantity = 1 }
            },
            PromoCode = "DISCOUNT10"
        };

        var (response, errors) = service.ProcessOrder(request);

        Assert.NotNull(response);
        Assert.Null(errors);
        Assert.Equal(2, response.Discounts.Count);

        var orderDiscount = response.Discounts.FirstOrDefault(d => d.Type == "order");
        var promoDiscount = response.Discounts.FirstOrDefault(d => d.Type == "promo");

        Assert.NotNull(orderDiscount);
        Assert.NotNull(promoDiscount);
        Assert.Equal(45.00m, Math.Round(orderDiscount.Value, 2));
        Assert.Equal(90.00m, Math.Round(promoDiscount.Value, 2));
        Assert.Equal(764.99m, response.Total);
    }

    [Fact]
    public void ProcessOrder_WithNonExistentProduct_ShouldReturnError()
    {
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 999, Quantity = 1 }
            }
        };

        var (response, errors) = service.ProcessOrder(request);

        Assert.Null(response);
        Assert.NotNull(errors);
        Assert.Contains("Le produit avec l'identifiant 999 n'existe pas", errors.Errors);
    }

    [Fact]
    public void ProcessOrder_WithInsufficientStock_ShouldReturnError()
    {
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 1, Quantity = 100 }
            }
        };

        var (response, errors) = service.ProcessOrder(request);

        Assert.Null(response);
        Assert.NotNull(errors);
        Assert.Contains("Il ne reste que 15 exemplaire pour le produit Ordinateur Portable", errors.Errors);
    }

    [Fact]
    public void ProcessOrder_WithMultipleErrors_ShouldReturnAllErrors()
    {
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 999, Quantity = 1 },
                new() { Id = 1, Quantity = 100 }
            }
        };

        var (response, errors) = service.ProcessOrder(request);

        Assert.Null(response);
        Assert.NotNull(errors);
        Assert.Equal(2, errors.Errors.Count);
        Assert.Contains("Le produit avec l'identifiant 999 n'existe pas", errors.Errors);
        Assert.Contains("Il ne reste que 15 exemplaire pour le produit Ordinateur Portable", errors.Errors);
    }

    [Fact]
    public void ProcessOrder_SuccessfulOrder_ShouldUpdateStock()
    {
        var productService = new ProductService();
        var service = new OrderService(productService);

        var initialStock = productService.GetProductById(1)!.Stock;

        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 1, Quantity = 3 }
            }
        };

        var (response, errors) = service.ProcessOrder(request);

        Assert.NotNull(response);
        Assert.Null(errors);

        var updatedStock = productService.GetProductById(1)!.Stock;
        Assert.Equal(initialStock - 3, updatedStock);
    }

    [Fact]
    public void ProcessOrder_MultipleProducts_ShouldCalculateCorrectTotal()
    {
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 2, Quantity = 2 },
                new() { Id = 3, Quantity = 1 }
            }
        };

        var (response, errors) = service.ProcessOrder(request);

        Assert.NotNull(response);
        Assert.Null(errors);
        Assert.Equal(2, response.Products.Count);
        Assert.Single(response.Discounts);
        Assert.Equal("order", response.Discounts[0].Type);
        Assert.Equal(132.97m, response.Total);
    }

    [Fact]
    public void ProcessOrder_WithDiscount20AndOver100_ShouldApply25PercentTotal()
    {
        var service = CreateOrderService();
        var request = new OrderRequest
        {
            Products = new List<ProductOrderRequest>
            {
                new() { Id = 4, Quantity = 1 }
            },
            PromoCode = "DISCOUNT20"
        };

        var (response, errors) = service.ProcessOrder(request);

        Assert.NotNull(response);
        Assert.Null(errors);
        Assert.Equal(2, response.Discounts.Count);

        var totalDiscounts = Math.Round(response.Discounts.Sum(d => d.Value), 2);
        Assert.Equal(87.50m, totalDiscounts);
        Assert.Equal(262.49m, response.Total);
    }
}
