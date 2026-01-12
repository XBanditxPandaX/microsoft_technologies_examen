using MicrosoftExam.ApiService.Models;

namespace MicrosoftExam.ApiService.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Ordinateur Portable", Price = 899.99m, Stock = 15 },
        new Product { Id = 2, Name = "Souris Sans Fil", Price = 29.99m, Stock = 50 },
        new Product { Id = 3, Name = "Clavier Mécanique", Price = 79.99m, Stock = 30 },
        new Product { Id = 4, Name = "Écran 27 pouces", Price = 349.99m, Stock = 10 },
        new Product { Id = 5, Name = "Webcam HD", Price = 59.99m, Stock = 25 }
    };

    private readonly Dictionary<string, decimal> _promoCodes = new()
    {
        { "DISCOUNT20", 0.20m },
        { "DISCOUNT10", 0.10m }
    };

    public List<Product> GetAllProducts()
    {
        return _products;
    }

    public Product? GetProductById(int id)
    {
        return _products.FirstOrDefault(p => p.Id == id);
    }

    public void UpdateStock(int productId, int quantity)
    {
        var product = _products.FirstOrDefault(p => p.Id == productId);
        if (product != null)
        {
            product.Stock -= quantity;
        }
    }

    public decimal? GetPromoCodeValue(string promoCode)
    {
        if (_promoCodes.TryGetValue(promoCode.ToUpper(), out var value))
        {
            return value;
        }
        return null;
    }
}
