namespace Mailtrap.ContactSegments.Models;


/// <summary>
/// Represents contact segment details.
/// </summary>
public sealed record ContactSegment
{
    /// <summary>
    /// Gets or sets contact segment identifier.
    /// </summary>
    ///
    /// <value>
    /// Contact segment identifier.
    /// </value>
    [JsonPropertyName("id")]
    [JsonPropertyOrder(1)]
    public long Id { get; set; }

    /// <summary>
    /// Gets or sets contact segment name.
    /// </summary>
    ///
    /// <value>
    /// Contact segment name.
    /// </value>
    [JsonPropertyName("name")]
    [JsonPropertyOrder(2)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets the groups of conditions of the contact segment.<br/>
    /// A contact matches when it matches every condition of at least one group.
    /// </summary>
    ///
    /// <value>
    /// Groups of conditions. Empty when the segment has no conditions.
    /// </value>
    [JsonPropertyName("conditions")]
    [JsonPropertyOrder(3)]
    [JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
    public IList<IList<ContactSegmentCondition>> Conditions { get; } = [];

    /// <summary>
    /// Gets or sets the date and time the contact segment was created.
    /// </summary>
    ///
    /// <value>
    /// Creation timestamp.
    /// </value>
    [JsonPropertyName("created_at")]
    [JsonPropertyOrder(4)]
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the date and time the contact segment was last updated.
    /// </summary>
    ///
    /// <value>
    /// Last update timestamp.
    /// </value>
    [JsonPropertyName("updated_at")]
    [JsonPropertyOrder(5)]
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>
    /// Gets or sets the contact counts of the contact segment.
    /// </summary>
    ///
    /// <value>
    /// Contact counts, or <see langword="null"/> when they are not returned.
    /// </value>
    ///
    /// <remarks>
    /// Returned by the contact segment get operation only, not by the list, create and update operations.
    /// </remarks>
    [JsonPropertyName("stats")]
    [JsonPropertyOrder(6)]
    public ContactSegmentStats? Stats { get; set; }
}
