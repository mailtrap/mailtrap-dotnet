namespace Mailtrap.ContactSegments;


/// <summary>
/// Represents contact segment resource.
/// </summary>
public interface IContactSegmentResource : IRestResource
{
    /// <summary>
    /// Gets details of the contact segment, represented by the current resource instance,
    /// with its contact counts in <see cref="ContactSegment.Stats"/>.
    /// </summary>
    ///
    /// <param name="cancellationToken">
    /// Token to control operation cancellation.
    /// </param>
    ///
    /// <returns>
    /// Requested contact segment details.
    /// </returns>
    public Task<ContactSegment> GetDetails(CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the contact segment, represented by the current resource instance, with details specified by <paramref name="request"/>.<br/>
    /// Properties left <see langword="null"/> in the request stay as they are.
    /// </summary>
    ///
    /// <param name="request">
    /// Contact segment details for update.
    /// </param>
    ///
    /// <param name="cancellationToken">
    /// <inheritdoc cref="GetDetails(CancellationToken)" path="/param[@name='cancellationToken']"/>
    /// </param>
    ///
    /// <returns>
    /// Updated contact segment details.
    /// </returns>
    ///
    /// <remarks>
    /// The API rejects a taken name or invalid conditions with HTTP 422, and nothing is saved.
    /// </remarks>
    public Task<ContactSegment> Update(UpdateContactSegmentRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a contact segment, represented by the current resource instance.
    /// </summary>
    ///
    /// <param name="cancellationToken">
    /// <inheritdoc cref="GetDetails(CancellationToken)" path="/param[@name='cancellationToken']"/>
    /// </param>
    ///
    /// <returns>
    /// Nothing is returned upon successful deletion.
    /// </returns>
    ///
    /// <remarks>
    /// <para>
    /// After deletion of the contact segment, represented by the current resource instance, it will no longer be available.<br />
    /// Thus any further operations on it will result in an error.
    /// </para>
    /// <para>
    /// The API answers with HTTP 422 while a campaign that uses the segment is scheduled, under review, queued or sending.
    /// </para>
    /// </remarks>
    public Task Delete(CancellationToken cancellationToken = default);
}
