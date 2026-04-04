using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// A compact summary of which inventory feature types are present for an event,
/// allowing callers to quickly determine which related APIs are relevant without
/// fetching full ticket or inventory data.
/// </summary>
public record BasicInventoryInfo
{
    /// <summary><see langword="true"/> if the event has at least one inventory tier defined.</summary>
    [JsonPropertyName("has_inventory_tiers")]
    public bool? HasInventoryTiers { get; set; }

    /// <summary><see langword="true"/> if the event offers add-on ticket classes.</summary>
    [JsonPropertyName("has_add_ons")]
    public bool? HasAddOns { get; set; }

    /// <summary><see langword="true"/> if the event has at least one ticket class defined.</summary>
    [JsonPropertyName("has_ticket_classes")]
    public bool? HasTicketClasses { get; set; }

    /// <summary><see langword="true"/> if the event accepts donation-based ticket classes.</summary>
    [JsonPropertyName("has_donations")]
    public bool? HasDonations { get; set; }

    /// <summary><see langword="true"/> if the event has ticket rules configured.</summary>
    [JsonPropertyName("has_ticket_rules")]
    public bool? HasTicketRules { get; set; }

    /// <summary><see langword="true"/> if the event uses tiered admission pricing.</summary>
    [JsonPropertyName("has_admission_tiers")]
    public bool? HasAdmissionTiers { get; set; }

    /// <summary><see langword="true"/> if the event has seat holds defined on its inventory tiers.</summary>
    [JsonPropertyName("has_holds")]
    public bool? HasHolds { get; set; }
}
