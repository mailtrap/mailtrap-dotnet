namespace Mailtrap.ContactSegments.Models;


/// <summary>
/// Represents a paginated page of contact segments.
/// </summary>
public sealed record ContactSegmentList
{
    /// <summary>
    /// Gets the page of contact segments, oldest first.
    /// </summary>
    ///
    /// <value>
    /// Page of contact segments, without contact counts.
    /// </value>
    [JsonPropertyName("data")]
    [JsonPropertyOrder(1)]
    [JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
    public IList<ContactSegment> Data { get; } = [];

    /// <summary>
    /// Gets or sets the page-token pagination metadata.
    /// </summary>
    ///
    /// <value>
    /// Pagination metadata, or <see langword="null"/> when not present.
    /// </value>
    [JsonPropertyName("pagination")]
    [JsonPropertyOrder(2)]
    public Pagination? Pagination { get; set; }
}
