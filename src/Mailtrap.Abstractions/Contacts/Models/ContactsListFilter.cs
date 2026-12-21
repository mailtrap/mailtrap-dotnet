namespace Mailtrap.Contacts.Models;


/// <summary>
/// Represents a set of filtering and pagination parameters for listing contacts.<br/>
/// Only the parameters that are set are sent. A contact must match all of them.
/// </summary>
public sealed record ContactsListFilter
{
    /// <summary>
    /// Gets or sets the identifier of the contact list to filter by.
    /// </summary>
    ///
    /// <value>
    /// Contact list identifier, or <see langword="null"/> for no filtering.
    /// </value>
    public long? ListId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the contact segment to filter by.<br/>
    /// Unsubscribed contacts that match the segment are returned too.
    /// </summary>
    ///
    /// <value>
    /// Contact segment identifier, or <see langword="null"/> for no filtering.
    /// </value>
    public long? SegmentId { get; set; }

    /// <summary>
    /// Gets or sets the subscription status to filter by.
    /// </summary>
    ///
    /// <value>
    /// <see cref="ContactStatus.Subscribed"/>, <see cref="ContactStatus.Unsubscribed"/>,
    /// or <see langword="null"/> or <c>ContactStatus.None</c> for no filtering.
    /// </value>
    public ContactStatus? Status { get; set; }

    /// <summary>
    /// Gets or sets the email filter (case-insensitive substring match).
    /// </summary>
    ///
    /// <value>
    /// Part of the email to filter by, or <see langword="null"/> for no filtering.
    /// </value>
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets the number of contacts per page.
    /// </summary>
    ///
    /// <value>
    /// Number of contacts per page. Defaults to <c>25</c> and is capped at <c>50</c> by the API.
    /// </value>
    public int? PerPage { get; set; }

    /// <summary>
    /// Gets or sets the cursor of the page to retrieve.
    /// </summary>
    ///
    /// <value>
    /// <see cref="CursorPagination.NextToken"/> from the previous page,
    /// or <see langword="null"/> for the first page.
    /// </value>
    public string? Token { get; set; }
}
