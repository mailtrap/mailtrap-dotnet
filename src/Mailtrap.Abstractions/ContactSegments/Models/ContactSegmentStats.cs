namespace Mailtrap.ContactSegments.Models;


/// <summary>
/// Represents the contact counts of a contact segment.
/// </summary>
public sealed record ContactSegmentStats
{
    /// <summary>
    /// Gets or sets the number of contacts that match the segment's conditions.
    /// </summary>
    ///
    /// <value>
    /// Number of matching contacts, unsubscribed ones included.
    /// </value>
    [JsonPropertyName("contacts_count")]
    [JsonPropertyOrder(1)]
    public int ContactsCount { get; set; }

    /// <summary>
    /// Gets or sets the number of subscribed contacts that match the segment's conditions.
    /// </summary>
    ///
    /// <value>
    /// Number of matching subscribed contacts.
    /// </value>
    [JsonPropertyName("subscribed_contacts_count")]
    [JsonPropertyOrder(2)]
    public int SubscribedContactsCount { get; set; }
}
