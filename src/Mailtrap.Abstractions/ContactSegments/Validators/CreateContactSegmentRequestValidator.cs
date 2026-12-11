namespace Mailtrap.ContactSegments.Validators;


/// <summary>
/// Validator for <see cref="CreateContactSegmentRequest"/> requests.<br/>
/// Ensures contact segment's name is not empty and length doesn't exceed 255 characters.
/// Conditions are checked by the API.
/// </summary>
public sealed class CreateContactSegmentRequestValidator : AbstractValidator<CreateContactSegmentRequest>
{
    /// <summary>
    /// Static validator instance for reuse.
    /// </summary>
    public static CreateContactSegmentRequestValidator Instance { get; } = new();

    /// <summary>
    /// Primary constructor.
    /// </summary>
    public CreateContactSegmentRequestValidator()
    {
        RuleFor(r => r.Name).NotEmpty().MaximumLength(255);
    }
}
