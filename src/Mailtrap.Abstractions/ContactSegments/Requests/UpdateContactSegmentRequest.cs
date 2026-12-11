namespace Mailtrap.ContactSegments.Requests;


/// <summary>
/// Request object for updating a contact segment.<br/>
/// The request body is sent flat (no envelope). All properties are optional -
/// only properties set on the request are sent and changed.
/// </summary>
public sealed record UpdateContactSegmentRequest : IValidatable
{
    /// <summary>
    /// Gets or sets contact segment name.
    /// </summary>
    ///
    /// <value>
    /// Contact segment name, or <see langword="null"/> to leave unchanged.
    /// Must be unique among the account's segments.
    /// </value>
    [JsonPropertyName("name")]
    [JsonPropertyOrder(1)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the groups of conditions of the contact segment.<br/>
    /// Replaces all conditions at once.
    /// </summary>
    ///
    /// <value>
    /// Groups of conditions, an empty list to remove all conditions,
    /// or <see langword="null"/> to leave unchanged.
    /// </value>
    ///
    /// <remarks>
    /// See the Contact Segments section of the API docs for the fields, operators and values.
    /// </remarks>
    [JsonPropertyName("conditions")]
    [JsonPropertyOrder(2)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IList<IList<ContactSegmentCondition>>? Conditions { get; set; }


    /// <inheritdoc/>
    public ValidationResult Validate()
    {
        return UpdateContactSegmentRequestValidator.Instance
            .Validate(this)
            .ToMailtrapValidationResult();
    }
}
