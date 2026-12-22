namespace Mailtrap.ContactSegments.Models;


/// <summary>
/// Represents a set of pagination parameters for listing contact segments.
/// </summary>
public sealed record ContactSegmentListFilter
{
    /// <summary>
    /// Gets or sets the page number to retrieve (page-token pagination).
    /// </summary>
    ///
    /// <value>
    /// Page number to retrieve. Defaults to <c>1</c> when not specified.
    /// </value>
    public int? Token { get; set; }

    /// <summary>
    /// Gets or sets the number of contact segments per page.
    /// </summary>
    ///
    /// <value>
    /// Number of contact segments per page. Defaults to <c>50</c> and is capped at <c>100</c> by the API.
    /// </value>
    public int? PerPage { get; set; }
}
