namespace Mailtrap.ContactSegments.Models;


/// <summary>
/// Represents a single condition of a contact segment.
/// </summary>
///
/// <remarks>
/// Used both in contact segment responses and in create and update requests.<br/>
/// See the Contact Segments section of the API docs for the fields, operators and values.
/// The SDK doesn't check them: the API rejects an invalid condition with HTTP 422.
/// </remarks>
public sealed record ContactSegmentCondition
{
    /// <summary>
    /// Gets or sets the field the condition applies to.
    /// </summary>
    ///
    /// <value>
    /// Field name, for example <c>email</c> or <c>fields.company</c>.
    /// </value>
    [JsonPropertyName("name")]
    [JsonPropertyOrder(1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the operator of the condition.
    /// </summary>
    ///
    /// <value>
    /// Operator name, for example <c>ci_contain</c>.
    /// </value>
    [JsonPropertyName("operator")]
    [JsonPropertyOrder(2)]
    public string Operator { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the value of the condition.
    /// </summary>
    ///
    /// <value>
    /// Any JSON value the operator takes: a string, a date as a <c>YYYY-MM-DD</c> string,
    /// a number, a list, a list of inner <see cref="ContactSegmentCondition"/> objects,
    /// or <see langword="null"/> for operators that take none.
    /// </value>
    ///
    /// <remarks>
    /// Values read from a response are <see cref="JsonElement"/> instances, or <see langword="null"/>.
    /// A <see langword="null"/> value is sent as <c>null</c>.
    /// </remarks>
    [JsonPropertyName("value")]
    [JsonPropertyOrder(3)]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public object? Value { get; set; }
}
