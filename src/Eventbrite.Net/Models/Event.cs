using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents an Eventbrite event, including all core fields, visibility settings,
/// capacity configuration, series metadata, ticketing flags, foreign-key identifiers,
/// and optional expanded sub-objects.
/// </summary>
public record Event : EventbriteObject
{
    // Core fields
    /// <summary>The event title as a multipart text object containing plain-text and HTML variants.</summary>
    [JsonPropertyName("name")]
    public MultipartText? Name { get; set; }

    /// <summary>The long-form event description in plain-text and HTML.</summary>
    [JsonPropertyName("description")]
    public MultipartText? Description { get; set; }

    /// <summary>A short plain-text summary of the event (max 140 characters).</summary>
    [JsonPropertyName("summary")]
    public string? Summary { get; set; }

    /// <summary>The public Eventbrite URL for this event's listing page.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>A custom vanity URL for the event, if one has been set.</summary>
    [JsonPropertyName("vanity_url")]
    public string? VanityUrl { get; set; }

    /// <summary>The date and time the event starts, with UTC, local, and timezone representations.</summary>
    [JsonPropertyName("start")]
    public EventbriteDate? Start { get; set; }

    /// <summary>The date and time the event ends, with UTC, local, and timezone representations.</summary>
    [JsonPropertyName("end")]
    public EventbriteDate? End { get; set; }

    /// <summary>The UTC date and time when the event was created.</summary>
    [JsonPropertyName("created")]
    public DateTime? Created { get; set; }

    /// <summary>The UTC date and time when the event was last modified.</summary>
    [JsonPropertyName("changed")]
    public DateTime? Changed { get; set; }

    /// <summary>The UTC date and time when the event was published, or <see langword="null"/> if still a draft.</summary>
    [JsonPropertyName("published")]
    public DateTime? Published { get; set; }

    /// <summary>The current lifecycle status of the event (e.g. <c>"draft"</c>, <c>"live"</c>, <c>"canceled"</c>).</summary>
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    /// <summary>The ISO 4217 currency code used for this event's ticket prices.</summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>The BCP 47 locale for the event (e.g. <c>"en_US"</c>).</summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>The platform or origin that created the event (e.g. <c>"api"</c>).</summary>
    [JsonPropertyName("source")]
    public string? Source { get; set; }

    /// <summary>The API schema version string associated with this event object.</summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }

    // Visibility & settings
    /// <summary><see langword="true"/> if the event is publicly listed in Eventbrite search results.</summary>
    [JsonPropertyName("listed")]
    public bool? Listed { get; set; }

    /// <summary><see langword="true"/> if attendees are allowed to share the event on social media.</summary>
    [JsonPropertyName("shareable")]
    public bool? Shareable { get; set; }

    /// <summary><see langword="true"/> if attendance requires a personal invitation.</summary>
    [JsonPropertyName("invite_only")]
    public bool? InviteOnly { get; set; }

    /// <summary><see langword="true"/> if the event takes place entirely online with no physical venue.</summary>
    [JsonPropertyName("online_event")]
    public bool? OnlineEvent { get; set; }

    /// <summary><see langword="true"/> if the remaining ticket count is shown on the event listing.</summary>
    [JsonPropertyName("show_remaining")]
    public bool? ShowRemaining { get; set; }

    /// <summary><see langword="true"/> if the start date is hidden from the public event listing.</summary>
    [JsonPropertyName("hide_start_date")]
    public bool? HideStartDate { get; set; }

    /// <summary><see langword="true"/> if the end date is hidden from the public event listing.</summary>
    [JsonPropertyName("hide_end_date")]
    public bool? HideEndDate { get; set; }

    /// <summary><see langword="true"/> if the event is locked and no further changes can be made.</summary>
    [JsonPropertyName("is_locked")]
    public bool? IsLocked { get; set; }

    /// <summary>The privacy setting for the event (e.g. <c>"unlocked"</c>).</summary>
    [JsonPropertyName("privacy_setting")]
    public string? PrivacySetting { get; set; }

    /// <summary>An optional password required to view or register for the event.</summary>
    [JsonPropertyName("password")]
    public string? Password { get; set; }

    /// <summary>The checkout session time limit in seconds before an unpurchased cart expires.</summary>
    [JsonPropertyName("tx_time_limit")]
    public int? TxTimeLimit { get; set; }

    // Capacity & seating
    /// <summary>The total attendee capacity for the event.</summary>
    [JsonPropertyName("capacity")]
    public int? Capacity { get; set; }

    /// <summary><see langword="true"/> if capacity is set to a custom value rather than derived from ticket totals.</summary>
    [JsonPropertyName("capacity_is_custom")]
    public bool? CapacityIsCustom { get; set; }

    /// <summary><see langword="true"/> if the event uses reserved (assigned) seating.</summary>
    [JsonPropertyName("is_reserved_seating")]
    public bool? IsReservedSeating { get; set; }

    /// <summary><see langword="true"/> if attendees can choose their own seat during checkout.</summary>
    [JsonPropertyName("show_pick_a_seat")]
    public bool? ShowPickASeat { get; set; }

    /// <summary><see langword="true"/> if a thumbnail of the seat map is shown on the event listing.</summary>
    [JsonPropertyName("show_seatmap_thumbnail")]
    public bool? ShowSeatmapThumbnail { get; set; }

    /// <summary><see langword="true"/> if seat-map thumbnail sections are rendered with their assigned colors.</summary>
    [JsonPropertyName("show_colors_in_seatmap_thumbnail")]
    public bool? ShowColorsInSeatmapThumbnail { get; set; }

    // Series
    /// <summary><see langword="true"/> if this event belongs to a recurring series.</summary>
    [JsonPropertyName("is_series")]
    public bool? IsSeries { get; set; }

    /// <summary><see langword="true"/> if this event is the parent record of a recurring series.</summary>
    [JsonPropertyName("is_series_parent")]
    public bool? IsSeriesParent { get; set; }

    /// <summary>The unique identifier of the series this event belongs to, or <see langword="null"/> if it is not part of a series.</summary>
    [JsonPropertyName("series_id")]
    public string? SeriesId { get; set; }

    // Ticketing
    /// <summary><see langword="true"/> if all ticket types for this event are free.</summary>
    [JsonPropertyName("is_free")]
    public bool? IsFree { get; set; }

    /// <summary>The inventory management type (e.g. <c>"limited"</c>, <c>"unlimited"</c>).</summary>
    [JsonPropertyName("inventory_type")]
    public string? InventoryType { get; set; }

    /// <summary><see langword="true"/> if ticketing is handled by an external provider rather than Eventbrite.</summary>
    [JsonPropertyName("is_externally_ticketed")]
    public bool? IsExternallyTicketed { get; set; }

    /// <summary>The Facebook event identifier linked to this Eventbrite event, if any.</summary>
    [JsonPropertyName("facebook_event_id")]
    public string? FacebookEventId { get; set; }

    /// <summary><see langword="true"/> if the event has associated digital/virtual content for attendees.</summary>
    [JsonPropertyName("has_digital_content")]
    public bool? HasDigitalContent { get; set; }

    // Foreign keys
    /// <summary>The unique identifier of the organization that owns this event.</summary>
    [JsonPropertyName("organization_id")]
    public string? OrganizationId { get; set; }

    /// <summary>The Eventbrite media identifier for the event's logo image.</summary>
    [JsonPropertyName("logo_id")]
    public string? LogoId { get; set; }

    /// <summary>The unique identifier of the organizer associated with this event.</summary>
    [JsonPropertyName("organizer_id")]
    public string? OrganizerId { get; set; }

    /// <summary>The unique identifier of the venue where the event takes place.</summary>
    [JsonPropertyName("venue_id")]
    public string? VenueId { get; set; }

    /// <summary>The unique identifier of the top-level category this event belongs to.</summary>
    [JsonPropertyName("category_id")]
    public string? CategoryId { get; set; }

    /// <summary>The unique identifier of the subcategory this event belongs to.</summary>
    [JsonPropertyName("subcategory_id")]
    public string? SubcategoryId { get; set; }

    /// <summary>The unique identifier of the event format (e.g. conference, concert).</summary>
    [JsonPropertyName("format_id")]
    public string? FormatId { get; set; }

    // Expansions
    /// <summary>The event logo image; populated when the <c>logo</c> expansion is requested.</summary>
    [JsonPropertyName("logo")]
    public Image? Logo { get; set; }

    /// <summary>The organizer profile; populated when the <c>organizer</c> expansion is requested.</summary>
    [JsonPropertyName("organizer")]
    public Organizer? Organizer { get; set; }

    /// <summary>The venue details; populated when the <c>venue</c> expansion is requested.</summary>
    [JsonPropertyName("venue")]
    public Venue? Venue { get; set; }

    /// <summary>The event format details; populated when the <c>format</c> expansion is requested.</summary>
    [JsonPropertyName("format")]
    public Format? Format { get; set; }

    /// <summary>The top-level category details; populated when the <c>category</c> expansion is requested.</summary>
    [JsonPropertyName("category")]
    public Category? Category { get; set; }

    /// <summary>The subcategory details; populated when the <c>subcategory</c> expansion is requested.</summary>
    [JsonPropertyName("subcategory")]
    public Subcategory? Subcategory { get; set; }

    /// <summary>Music-specific metadata; populated when the <c>music_properties</c> expansion is requested.</summary>
    [JsonPropertyName("music_properties")]
    public MusicProperties? MusicProperties { get; set; }

    /// <summary>The authenticated user's bookmark status for this event; populated when the <c>bookmark_info</c> expansion is requested.</summary>
    [JsonPropertyName("bookmark_info")]
    public BookmarkInfo? BookmarkInfo { get; set; }

    /// <summary>Ticket availability summary; populated when the <c>ticket_availability</c> expansion is requested.</summary>
    [JsonPropertyName("ticket_availability")]
    public TicketAvailability? TicketAvailability { get; set; }

    /// <summary>External ticketing configuration; populated when the <c>external_ticketing</c> expansion is requested.</summary>
    [JsonPropertyName("external_ticketing")]
    public ExternalTicketing? ExternalTicketing { get; set; }

    /// <summary>Sales status and availability information; populated when the <c>event_sales_status</c> expansion is requested.</summary>
    [JsonPropertyName("event_sales_status")]
    public EventSalesStatus? EventSalesStatus { get; set; }

    /// <summary>Checkout configuration details; populated when the <c>checkout_settings</c> expansion is requested.</summary>
    [JsonPropertyName("checkout_settings")]
    public CheckoutSettings? CheckoutSettings { get; set; }

    /// <summary>High-level inventory summary; populated when the <c>basic_inventory_info</c> expansion is requested.</summary>
    [JsonPropertyName("basic_inventory_info")]
    public BasicInventoryInfo? BasicInventoryInfo { get; set; }

    /// <summary>Public listing metadata; populated when the <c>listing_properties</c> expansion is requested.</summary>
    [JsonPropertyName("listing_properties")]
    public EventListingProperties? ListingProperties { get; set; }
}

/// <summary>
/// A paged list of <see cref="Event"/> objects returned by event list endpoints.
/// </summary>
public record EventListResponse
{
    /// <summary>The events returned on the current page.</summary>
    [JsonPropertyName("events")]
    public Event[]? Events { get; set; }

    /// <summary>Pagination metadata for retrieving additional pages.</summary>
    [JsonPropertyName("pagination")]
    public Pagination? Pagination { get; set; }
}