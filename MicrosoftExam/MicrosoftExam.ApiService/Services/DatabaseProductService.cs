using MicrosoftExam.ApiService.Data;
using MicrosoftExam.ApiService.Models;

namespace MicrosoftExam.ApiService.Services;

public class DatabaseProductService : IProductService
{
    private readonly ECommerceDbContext _context;

    public DatabaseProductService(ECommerceDbContext context)
    {
        _context = context;
    }

    public List<Product> GetAllProducts()
    {
        return _context.Products
            .Select(p => new Product
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock
            })
            .ToList();
    }

    public Product? GetProductById(int id)
    {
        var productEntity = _context.Products.Find(id);
        if (productEntity == null)
            return null;

        return new Product
        {
            Id = productEntity.Id,
            Name = productEntity.Name,
            Price = productEntity.Price,
            Stock = productEntity.Stock
        };
    }

    public void UpdateStock(int productId, int quantity)
    {
        var product = _context.Products.Find(productId);
        if (product != null)
        {
            product.Stock -= quantity;
            _context.SaveChanges();
        }
    }

    public decimal? GetPromoCodeValue(string promoCode)
    {
        var promo = _context.PromoCodes
            .FirstOrDefault(p => p.Code.ToUpper() == promoCode.ToUpper());

        return promo?.DiscountRate;
    }
}
