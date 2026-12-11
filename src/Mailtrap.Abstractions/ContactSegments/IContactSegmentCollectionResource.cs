namespace Mailtrap.ContactSegments;


/// <summary>
/// Represents the contact segment collection resource.
/// </summary>
public interface IContactSegmentCollectionResource : IRestResource
{
    /// <summary>
    /// Gets a paginated list of the account's contact segments, oldest first.<br/>
    /// Each segment comes with its conditions but without contact counts.
    /// </summary>
    ///
    /// <param name="filter">
    /// Optional pagination parameters.
    /// </param>
    ///
    /// <param name="cancellationToken">
    /// Token to control operation cancellation.
    /// </param>
    ///
    /// <returns>
    /// A page of contact segments and the pagination metadata.
    /// </returns>
    public Task<ContactSegmentList> GetAll(ContactSegmentListFilter? filter = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new contact segment with details specified by <paramref name="request"/>.
    /// </summary>
    ///
    /// <param name="request">
    /// The request containing contact segment details for creation.
    /// </param>
    ///
    /// <param name="cancellationToken">
    /// <inheritdoc cref="GetAll(ContactSegmentListFilter, CancellationToken)" path="/param[@name='cancellationToken']"/>
    /// </param>
    ///
    /// <returns>
    /// Created contact segment details.
    /// </returns>
    ///
    /// <remarks>
    /// The API rejects a taken name or invalid conditions with HTTP 422, and nothing is saved.
    /// </remarks>
    public Task<ContactSegment> Create(CreateContactSegmentRequest request, CancellationToken cancellationToken = default);
}
