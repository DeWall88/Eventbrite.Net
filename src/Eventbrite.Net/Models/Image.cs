using System.Text.Json.Serialization;

namespace Eventbrite.Models;

/// <summary>
/// Represents an image asset stored in the Eventbrite media library,
/// including its hosted URL, crop region, and original dimensions.
/// </summary>
public record Image
{
    /// <summary>The unique identifier of this image in the Eventbrite media library.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The publicly accessible URL of the cropped/display version of this image.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>The crop mask applied to the original image to produce the display version.</summary>
    [JsonPropertyName("crop_mask")]
    public CropMask? CropMask { get; set; }

    /// <summary>The original uncropped image with its full dimensions and URL.</summary>
    [JsonPropertyName("original")]
    public ImageOriginal? Original { get; set; }

    /// <summary>
    /// The aspect ratio of the display image expressed as a string
    /// (e.g. <c>16:9</c>).
    /// </summary>
    [JsonPropertyName("aspect_ratio")]
    public string? AspectRatio { get; set; }

    /// <summary>The dominant edge color of the image as a hex color code.</summary>
    [JsonPropertyName("edge_color")]
    public string? EdgeColor { get; set; }

    /// <summary>
    /// <see langword="true"/> if <see cref="EdgeColor"/> has been calculated and set for this image.
    /// </summary>
    [JsonPropertyName("edge_color_set")]
    public bool? EdgeColorSet { get; set; }
}

/// <summary>
/// Defines a rectangular crop region applied to an <see cref="Image"/>,
/// anchored at a top-left pixel coordinate with explicit width and height.
/// </summary>
public record CropMask
{
    /// <summary>The top-left pixel coordinate of the crop region.</summary>
    [JsonPropertyName("top_left")]
    public TopLeft? TopLeft { get; set; }

    /// <summary>The width of the crop region in pixels.</summary>
    [JsonPropertyName("width")]
    public int? Width { get; set; }

    /// <summary>The height of the crop region in pixels.</summary>
    [JsonPropertyName("height")]
    public int? Height { get; set; }
}

/// <summary>
/// Represents a pixel coordinate used as the anchor point of a <see cref="CropMask"/>.
/// </summary>
public record TopLeft
{
    /// <summary>The horizontal pixel offset from the left edge of the original image.</summary>
    [JsonPropertyName("x")]
    public int? X { get; set; }

    /// <summary>The vertical pixel offset from the top edge of the original image.</summary>
    [JsonPropertyName("y")]
    public int? Y { get; set; }
}

/// <summary>
/// The original uncropped source image, providing its hosted URL and pixel dimensions.
/// </summary>
public record ImageOriginal
{
    /// <summary>The publicly accessible URL of the original uncropped image.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>The width of the original image in pixels.</summary>
    [JsonPropertyName("width")]
    public int? Width { get; set; }

    /// <summary>The height of the original image in pixels.</summary>
    [JsonPropertyName("height")]
    public int? Height { get; set; }
}
