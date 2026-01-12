namespace MicrosoftExam.ApiService.Models;

public class OrderResponse
{
    public List<ProductOrderItem> Products { get; set; } = new();
    public List<Discount> Discounts { get; set; } = new();
    public decimal Total { get; set; }
}

public class ProductOrderItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal PricePerUnit { get; set; }
    public decimal Total { get; set; }
}

public class Discount
{
    public string Type { get; set; } = string.Empty;
    public decimal Value { get; set; }
}
