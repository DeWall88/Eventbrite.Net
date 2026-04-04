using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Full cost breakdown for an order, including the base price, all fees,
/// taxes, discounts, and their individual line-item components.
/// </summary>
public record OrderCosts
{
    /// <summary>The ticket face value before any fees or taxes.</summary>
    [JsonPropertyName("base_price")]
    public Currency? BasePrice { get; set; }

    /// <summary>The price shown to the buyer at checkout.</summary>
    [JsonPropertyName("display_price")]
    public Currency? DisplayPrice { get; set; }

    /// <summary>The service fee shown to the buyer at checkout.</summary>
    [JsonPropertyName("display_fee")]
    public Currency? DisplayFee { get; set; }

    /// <summary>The total amount charged to the buyer including all fees and taxes.</summary>
    [JsonPropertyName("gross")]
    public Currency? Gross { get; set; }

    /// <summary>The portion of the gross amount retained by Eventbrite as its platform fee.</summary>
    [JsonPropertyName("eventbrite_fee")]
    public Currency? EventbriteFee { get; set; }

    /// <summary>The payment-processing fee charged by the payment provider.</summary>
    [JsonPropertyName("payment_fee")]
    public Currency? PaymentFee { get; set; }

    /// <summary>Total tax collected on this order.</summary>
    [JsonPropertyName("tax")]
    public Currency? Tax { get; set; }

    /// <summary>The tax amount shown to the buyer at checkout.</summary>
    [JsonPropertyName("display_tax")]
    public Currency? DisplayTax { get; set; }

    /// <summary>The original price before any discount was applied.</summary>
    [JsonPropertyName("price_before_discount")]
    public Currency? PriceBeforeDiscount { get; set; }

    /// <summary>The monetary value of the discount that was applied.</summary>
    [JsonPropertyName("discount_amount")]
    public Currency? DiscountAmount { get; set; }

    /// <summary>The type of discount applied (e.g. <c>"coded"</c>, <c>"access"</c>).</summary>
    [JsonPropertyName("discount_type")]
    public string? DiscountType { get; set; }

    /// <summary>Itemized fee components that make up the total fees on this order.</summary>
    [JsonPropertyName("fee_components")]
    public CostComponent[]? FeeComponents { get; set; }

    /// <summary>Itemized tax components that make up the total taxes on this order.</summary>
    [JsonPropertyName("tax_components")]
    public CostComponent[]? TaxComponents { get; set; }

    /// <summary>Itemized shipping cost components on this order.</summary>
    [JsonPropertyName("shipping_components")]
    public CostComponent[]? ShippingComponents { get; set; }

    /// <summary><see langword="true"/> if Goods and Services Tax (GST) is applied to this order.</summary>
    [JsonPropertyName("has_gts_tax")]
    public bool? HasGtsTax { get; set; }

    /// <summary>The display name of the tax type applied (e.g. <c>"VAT"</c>, <c>"GST"</c>).</summary>
    [JsonPropertyName("tax_name")]
    public string? TaxName { get; set; }
}
