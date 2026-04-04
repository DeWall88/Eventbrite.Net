using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A single fee or tax line item within an order's cost breakdown,
/// describing who pays it, who receives it, and its monetary value.
/// </summary>
public record CostComponent
{
    /// <summary><see langword="true"/> if this component is an intermediate calculation step rather than a final charge.</summary>
    [JsonPropertyName("intermediate")]
    public bool? Intermediate { get; set; }

    /// <summary>Display name of the cost component (e.g. <c>"Service Fee"</c>).</summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>Internal identifier name used by Eventbrite for this component.</summary>
    [JsonPropertyName("internal_name")]
    public string? InternalName { get; set; }

    /// <summary>The logical grouping this component belongs to (e.g. <c>"fee"</c>, <c>"tax"</c>).</summary>
    [JsonPropertyName("group_name")]
    public string? GroupName { get; set; }

    /// <summary>The monetary value of this component.</summary>
    [JsonPropertyName("value")]
    public Currency? Value { get; set; }

    /// <summary>Any discount applied to this component, or <see langword="null"/> if none.</summary>
    [JsonPropertyName("discount")]
    public Discount? Discount { get; set; }

    /// <summary>The pricing rule key that produced this component.</summary>
    [JsonPropertyName("rule")]
    public string? Rule { get; set; }

    /// <summary>The base amount string used as the calculation input for this component.</summary>
    [JsonPropertyName("base")]
    public string? Base { get; set; }

    /// <summary>The fee bucket this component is assigned to (e.g. <c>"eb"</c> for Eventbrite).</summary>
    [JsonPropertyName("bucket")]
    public string? Bucket { get; set; }

    /// <summary>The party that receives this fee (e.g. <c>"organizer"</c>, <c>"eb"</c>).</summary>
    [JsonPropertyName("recipient")]
    public string? Recipient { get; set; }

    /// <summary>The party responsible for paying this fee (e.g. <c>"attendee"</c>, <c>"organizer"</c>).</summary>
    [JsonPropertyName("payer")]
    public string? Payer { get; set; }
}

