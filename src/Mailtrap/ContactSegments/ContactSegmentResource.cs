namespace Mailtrap.ContactSegments;


/// <summary>
/// Implementation of Contact Segment API operations.
/// </summary>
internal sealed class ContactSegmentResource : RestResource, IContactSegmentResource
{
    public ContactSegmentResource(IRestResourceCommandFactory restResourceCommandFactory, Uri resourceUri)
        : base(restResourceCommandFactory, resourceUri) { }


    public async Task<ContactSegment> GetDetails(CancellationToken cancellationToken = default)
    {
        var response = await Get<ContactSegmentResponseDto>(cancellationToken).ConfigureAwait(false);

        return response.ContactSegment;
    }

    public async Task<ContactSegment> Update(UpdateContactSegmentRequest request, CancellationToken cancellationToken = default)
    {
        var response = await Update<UpdateContactSegmentRequest, ContactSegmentResponseDto>(request, cancellationToken).ConfigureAwait(false);

        return response.ContactSegment;
    }

    public async Task Delete(CancellationToken cancellationToken = default)
        => await DeleteWithStatusCodeResult(cancellationToken).ConfigureAwait(false);
}
