namespace MicrosoftExam.ApiService.Data;

public class PromoCodeEntity
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public decimal DiscountRate { get; set; }
}
