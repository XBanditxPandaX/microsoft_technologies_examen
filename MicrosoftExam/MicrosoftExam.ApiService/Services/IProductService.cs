using MicrosoftExam.ApiService.Models;

namespace MicrosoftExam.ApiService.Services;

public interface IProductService
{
    List<Product> GetAllProducts();
    Product? GetProductById(int id);
    void UpdateStock(int productId, int quantity);
    decimal? GetPromoCodeValue(string promoCode);
}
