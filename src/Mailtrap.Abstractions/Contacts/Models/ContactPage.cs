namespace Mailtrap.Contacts.Models;


/// <summary>
/// Represents a page of contacts.
/// </summary>
public sealed record ContactPage
{
    /// <summary>
    /// Gets the page of contacts.
    /// </summary>
    ///
    /// <value>
    /// Page of contacts.
    /// </value>
    [JsonPropertyName("data")]
    [JsonPropertyOrder(1)]
    [JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
    public IList<Contact> Data { get; } = [];

    /// <summary>
    /// Gets or sets the cursor pagination metadata.
    /// </summary>
    ///
    /// <value>
    /// Pagination metadata, or <see langword="null"/> when not present.
    /// </value>
    [JsonPropertyName("pagination")]
    [JsonPropertyOrder(2)]
    public CursorPagination? Pagination { get; set; }
}
