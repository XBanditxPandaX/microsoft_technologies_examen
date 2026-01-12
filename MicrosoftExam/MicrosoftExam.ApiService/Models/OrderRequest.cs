namespace MicrosoftExam.ApiService.Models;

public class OrderRequest
{
    public List<ProductOrderRequest> Products { get; set; } = new();
    public string? PromoCode { get; set; }
}

public class ProductOrderRequest
{
    public int Id { get; set; }
    public int Quantity { get; set; }
}
