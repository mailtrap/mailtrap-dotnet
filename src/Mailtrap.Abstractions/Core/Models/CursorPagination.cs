namespace Mailtrap.Core.Models;


/// <summary>
/// Represents cursor pagination metadata for a paginated list response.<br/>
/// Tokens are opaque cursors, not page numbers: pass <see cref="NextToken"/> back to get the next page.
/// </summary>
public sealed record CursorPagination
{
    /// <summary>
    /// Gets or sets the cursor used for the current page.
    /// </summary>
    ///
    /// <value>
    /// Cursor used for the current page, or <see langword="null"/> on the first page.
    /// </value>
    [JsonPropertyName("token")]
    [JsonPropertyOrder(1)]
    public string? Token { get; set; }

    /// <summary>
    /// Gets or sets the cursor for the previous page.
    /// </summary>
    ///
    /// <value>
    /// Cursor for the previous page, or <see langword="null"/> when the list can't be walked backwards.
    /// </value>
    [JsonPropertyName("prev_token")]
    [JsonPropertyOrder(2)]
    public string? PrevToken { get; set; }

    /// <summary>
    /// Gets or sets the cursor for the next page.
    /// </summary>
    ///
    /// <value>
    /// Cursor for the next page, or <see langword="null"/> when a page comes back with fewer items than the page size.
    /// A full page always gets a cursor, so the page after it can be empty.
    /// </value>
    [JsonPropertyName("next_token")]
    [JsonPropertyOrder(3)]
    public string? NextToken { get; set; }

    /// <summary>
    /// Gets or sets the URL of the first page.
    /// </summary>
    ///
    /// <value>
    /// URL of the first page.
    /// </value>
    [JsonPropertyName("first_url")]
    [JsonPropertyOrder(4)]
    public Uri? FirstUrl { get; set; }

    /// <summary>
    /// Gets or sets the URL of the previous page.
    /// </summary>
    ///
    /// <value>
    /// URL of the previous page, or <see langword="null"/> when the list can't be walked backwards.
    /// </value>
    [JsonPropertyName("prev_url")]
    [JsonPropertyOrder(5)]
    public Uri? PrevUrl { get; set; }

    /// <summary>
    /// Gets or sets the URL of the current page.
    /// </summary>
    ///
    /// <value>
    /// URL of the current page.
    /// </value>
    [JsonPropertyName("current_url")]
    [JsonPropertyOrder(6)]
    public Uri? CurrentUrl { get; set; }

    /// <summary>
    /// Gets or sets the URL of the next page.
    /// </summary>
    ///
    /// <value>
    /// URL of the next page, or <see langword="null"/> when a page comes back with fewer items than the page size.
    /// A full page always gets one, so the page after it can be empty.
    /// </value>
    [JsonPropertyName("next_url")]
    [JsonPropertyOrder(7)]
    public Uri? NextUrl { get; set; }
}
