namespace Mailtrap.ContactSegments;


/// <summary>
/// Implementation of Contact Segment Collection resource.
/// </summary>
internal sealed class ContactSegmentCollectionResource : RestResource, IContactSegmentCollectionResource
{
    private const string TokenQueryParameter = "token";
    private const string PerPageQueryParameter = "per_page";


    public ContactSegmentCollectionResource(IRestResourceCommandFactory restResourceCommandFactory, Uri resourceUri)
        : base(restResourceCommandFactory, resourceUri) { }


    public async Task<ContactSegmentList> GetAll(ContactSegmentListFilter? filter = null, CancellationToken cancellationToken = default)
        => await RestResourceCommandFactory
            .CreateGet<ContactSegmentList>(CreateListUri(filter))
            .Execute(cancellationToken)
            .ConfigureAwait(false);

    public async Task<ContactSegment> Create(CreateContactSegmentRequest request, CancellationToken cancellationToken = default)
    {
        var response = await Create<CreateContactSegmentRequest, ContactSegmentResponseDto>(request, cancellationToken).ConfigureAwait(false);

        return response.ContactSegment;
    }


    private Uri CreateListUri(ContactSegmentListFilter? filter)
    {
        var uri = ResourceUri;

        if (filter is null)
        {
            return uri;
        }

        if (filter.Token is not null)
        {
            uri = uri.AppendQueryParameter(TokenQueryParameter, filter.Token.Value.ToUriSegment());
        }

        if (filter.PerPage is not null)
        {
            uri = uri.AppendQueryParameter(PerPageQueryParameter, filter.PerPage.Value.ToUriSegment());
        }

        return uri;
    }
}
