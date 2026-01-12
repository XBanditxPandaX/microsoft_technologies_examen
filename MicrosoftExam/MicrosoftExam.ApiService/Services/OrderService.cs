using MicrosoftExam.ApiService.Models;

namespace MicrosoftExam.ApiService.Services;

public class OrderService
{
    private readonly IProductService _productService;

    public OrderService(IProductService productService)
    {
        _productService = productService;
    }

    public (OrderResponse? response, ErrorResponse? errors) ProcessOrder(OrderRequest request)
    {
        var errors = new List<string>();

        var orderItems = new List<ProductOrderItem>();
        decimal subtotal = 0;

        foreach (var item in request.Products)
        {
            var product = _productService.GetProductById(item.Id);

            if (product == null)
            {
                errors.Add($"Le produit avec l'identifiant {item.Id} n'existe pas");
                continue;
            }

            if (item.Quantity > product.Stock)
            {
                errors.Add($"Il ne reste que {product.Stock} exemplaire pour le produit {product.Name}");
                continue;
            }

            decimal pricePerUnit = product.Price;
            decimal itemTotal = pricePerUnit * item.Quantity;

            if (item.Quantity > 5)
            {
                itemTotal *= 0.90m;
            }

            itemTotal = Math.Round(itemTotal, 2);

            orderItems.Add(new ProductOrderItem
            {
                Id = product.Id,
                Name = product.Name,
                Quantity = item.Quantity,
                PricePerUnit = pricePerUnit,
                Total = itemTotal
            });

            subtotal += itemTotal;
        }

        if (errors.Any())
        {
            return (null, new ErrorResponse { Errors = errors });
        }

        var discounts = new List<Discount>();

        decimal? promoCodeValue = null;
        if (!string.IsNullOrEmpty(request.PromoCode))
        {
            promoCodeValue = _productService.GetPromoCodeValue(request.PromoCode);
            if (promoCodeValue == null)
            {
                errors.Add("Le code promo est invalide");
            }
            else if (subtotal < 50)
            {
                errors.Add("Les codes promos ne sont valables qu'a partir de 50euros d achat");
            }
        }

        if (errors.Any())
        {
            return (null, new ErrorResponse { Errors = errors });
        }

        decimal totalBeforePromo = subtotal;

        if (totalBeforePromo > 100)
        {
            decimal orderDiscount = Math.Round(totalBeforePromo * 0.05m, 2);
            discounts.Add(new Discount { Type = "order", Value = orderDiscount });
        }

        if (promoCodeValue.HasValue)
        {
            decimal promoDiscount = Math.Round(totalBeforePromo * promoCodeValue.Value, 2);
            discounts.Add(new Discount { Type = "promo", Value = promoDiscount });
        }

        decimal totalDiscounts = discounts.Sum(d => d.Value);
        decimal finalTotal = totalBeforePromo - totalDiscounts;

        foreach (var item in request.Products)
        {
            _productService.UpdateStock(item.Id, item.Quantity);
        }

        return (new OrderResponse
        {
            Products = orderItems,
            Discounts = discounts,
            Total = Math.Round(finalTotal, 2)
        }, null);
    }
}
