namespace Mailtrap.ContactSegments.Validators;


/// <summary>
/// Validator for <see cref="UpdateContactSegmentRequest"/> requests.<br/>
/// All fields are optional; ensures a provided name is not empty and length doesn't exceed 255 characters.
/// Conditions are checked by the API.
/// </summary>
public sealed class UpdateContactSegmentRequestValidator : AbstractValidator<UpdateContactSegmentRequest>
{
    /// <summary>
    /// Static validator instance for reuse.
    /// </summary>
    public static UpdateContactSegmentRequestValidator Instance { get; } = new();

    /// <summary>
    /// Primary constructor.
    /// </summary>
    public UpdateContactSegmentRequestValidator()
    {
        When(r => r.Name is not null, () =>
        {
            RuleFor(r => r.Name).NotEmpty().MaximumLength(255);
        });
    }
}
