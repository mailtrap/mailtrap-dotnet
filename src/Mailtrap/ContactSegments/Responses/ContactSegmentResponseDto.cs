namespace Mailtrap.ContactSegments.Responses;


/// <summary>
/// Response DTO that unwraps a single contact segment from the <c>data</c> envelope.
/// </summary>
internal sealed record ContactSegmentResponseDto
{
    [JsonPropertyName("data")]
    [JsonPropertyOrder(1)]
    [JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
    public ContactSegment ContactSegment { get; } = new();
}
