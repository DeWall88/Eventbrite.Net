using System.Text.Json.Serialization;

namespace Eventbrite.Models;

#pragma warning disable CS1591

/// <summary>
/// Shared writable fields for event create and update requests.
/// </summary>
public abstract record EventRequestBase
{
    [JsonPropertyName("name")]
    public MultipartText? Name { get; set; }

    [JsonPropertyName("description")]
    public MultipartText? Description { get; set; }

    [JsonPropertyName("summary")]
    public string? Summary { get; set; }

    [JsonPropertyName("start")]
    public EventbriteDate? Start { get; set; }

    [JsonPropertyName("end")]
    public EventbriteDate? End { get; set; }

    [JsonPropertyName("listed")]
    public bool? Listed { get; set; }

    [JsonPropertyName("shareable")]
    public bool? Shareable { get; set; }

    [JsonPropertyName("invite_only")]
    public bool? InviteOnly { get; set; }

    [JsonPropertyName("online_event")]
    public bool? OnlineEvent { get; set; }

    [JsonPropertyName("show_remaining")]
    public bool? ShowRemaining { get; set; }

    [JsonPropertyName("hide_start_date")]
    public bool? HideStartDate { get; set; }

    [JsonPropertyName("hide_end_date")]
    public bool? HideEndDate { get; set; }

    [JsonPropertyName("privacy_setting")]
    public string? PrivacySetting { get; set; }

    [JsonPropertyName("password")]
    public string? Password { get; set; }

    [JsonPropertyName("tx_time_limit")]
    public int? TxTimeLimit { get; set; }

    [JsonPropertyName("capacity")]
    public int? Capacity { get; set; }

    [JsonPropertyName("is_reserved_seating")]
    public bool? IsReservedSeating { get; set; }

    [JsonPropertyName("show_pick_a_seat")]
    public bool? ShowPickASeat { get; set; }

    [JsonPropertyName("show_seatmap_thumbnail")]
    public bool? ShowSeatmapThumbnail { get; set; }

    [JsonPropertyName("show_colors_in_seatmap_thumbnail")]
    public bool? ShowColorsInSeatmapThumbnail { get; set; }

    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    [JsonPropertyName("logo_id")]
    public string? LogoId { get; set; }

    [JsonPropertyName("organizer_id")]
    public string? OrganizerId { get; set; }

    [JsonPropertyName("venue_id")]
    public string? VenueId { get; set; }

    [JsonPropertyName("category_id")]
    public string? CategoryId { get; set; }

    [JsonPropertyName("subcategory_id")]
    public string? SubcategoryId { get; set; }

    [JsonPropertyName("format_id")]
    public string? FormatId { get; set; }

    [JsonPropertyName("inventory_type")]
    public string? InventoryType { get; set; }
}

#pragma warning restore CS1591
