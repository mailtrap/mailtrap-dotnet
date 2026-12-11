namespace Mailtrap.ContactSegments.Requests;


/// <summary>
/// Request object for creating a contact segment.<br/>
/// The request body is sent flat (no envelope).
/// </summary>
public sealed record CreateContactSegmentRequest : IValidatable
{
    /// <summary>
    /// Gets or sets contact segment name.
    /// </summary>
    ///
    /// <value>
    /// Contact segment name. Must be unique among the account's segments.
    /// </value>
    [JsonPropertyName("name")]
    [JsonPropertyOrder(1)]
    [JsonRequired]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the groups of conditions of the contact segment.<br/>
    /// A contact matches when it matches every condition of at least one group.
    /// </summary>
    ///
    /// <value>
    /// Groups of conditions, or <see langword="null"/> to create the segment without conditions.
    /// </value>
    ///
    /// <remarks>
    /// See the Contact Segments section of the API docs for the fields, operators and values.
    /// </remarks>
    [JsonPropertyName("conditions")]
    [JsonPropertyOrder(2)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IList<IList<ContactSegmentCondition>>? Conditions { get; set; }


    /// <summary>
    /// Primary instance constructor.
    /// </summary>
    ///
    /// <param name="name">
    /// Name of the contact segment.
    /// </param>
    ///
    /// <remarks>
    /// The <paramref name="name"/> must be between 1 and 255 characters.
    /// </remarks>
    ///
    /// <exception cref="ArgumentNullException">
    /// When <paramref name="name"/> is <see langword="null"/> or <see cref="string.Empty"/>.
    /// </exception>
    [JsonConstructor]
    public CreateContactSegmentRequest(string name)
    {
        Ensure.NotNullOrEmpty(name, nameof(name));

        Name = name;
    }

    /// <summary>
    /// Parameterless instance constructor for serializers.
    /// </summary>
    public CreateContactSegmentRequest() { }


    /// <inheritdoc/>
    public ValidationResult Validate()
    {
        return CreateContactSegmentRequestValidator.Instance
            .Validate(this)
            .ToMailtrapValidationResult();
    }
}
