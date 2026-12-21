namespace Mailtrap.Contacts;

/// <summary>
/// Implementation of Contact Collection resource.
/// </summary>
internal sealed class ContactCollectionResource : RestResource, IContactCollectionResource
{
    private const string ExportsSegment = "exports";
    private const string ImportsSegment = "imports";
    private const string ListsSegment = "lists";
    private const string SegmentsSegment = "segments";
    private const string FieldsSegment = "fields";
    private const string EventsSegment = "events";

    private const string ListIdQueryParameter = "list_id";
    private const string SegmentIdQueryParameter = "segment_id";
    private const string StatusQueryParameter = "status";
    private const string EmailQueryParameter = "email";
    private const string PerPageQueryParameter = "per_page";
    private const string TokenQueryParameter = "token";

    public ContactCollectionResource(IRestResourceCommandFactory restResourceCommandFactory, Uri resourceUri)
        : base(restResourceCommandFactory, resourceUri) { }

    public IContactExportCollectionResource Exports()
        => new ContactExportCollectionResource(RestResourceCommandFactory, ResourceUri.Append(ExportsSegment));

    public IContactExportResource Export(long exportId)
            => new ContactExportResource(RestResourceCommandFactory, ResourceUri.Append(ExportsSegment).Append(exportId));

    public IContactImportCollectionResource Imports()
        => new ContactImportCollectionResource(RestResourceCommandFactory, ResourceUri.Append(ImportsSegment));

    public IContactImportResource Import(long importId)
            => new ContactImportResource(RestResourceCommandFactory, ResourceUri.Append(ImportsSegment).Append(importId));

    public IContactListCollectionResource Lists()
        => new ContactListCollectionResource(RestResourceCommandFactory, ResourceUri.Append(ListsSegment));

    public IContactListResource List(long listId)
            => new ContactListResource(RestResourceCommandFactory, ResourceUri.Append(ListsSegment).Append(listId));

    public IContactSegmentCollectionResource Segments()
        => new ContactSegmentCollectionResource(RestResourceCommandFactory, ResourceUri.Append(SegmentsSegment));

    public IContactSegmentResource Segment(long segmentId)
            => new ContactSegmentResource(RestResourceCommandFactory, ResourceUri.Append(SegmentsSegment).Append(segmentId));

    public IContactFieldCollectionResource Fields()
        => new ContactFieldCollectionResource(RestResourceCommandFactory, ResourceUri.Append(FieldsSegment));

    public IContactFieldResource Field(long fieldId)
            => new ContactFieldResource(RestResourceCommandFactory, ResourceUri.Append(FieldsSegment).Append(fieldId));

    public IContactEventCollectionResource Events(string contactId)
        => new ContactEventCollectionResource(RestResourceCommandFactory, ResourceUri.Append(contactId).Append(EventsSegment));

    public async Task<ContactPage> GetAll(ContactsListFilter? filter = null, CancellationToken cancellationToken = default)
        => await RestResourceCommandFactory
            .CreateGet<ContactPage>(CreateListUri(filter))
            .Execute(cancellationToken)
            .ConfigureAwait(false);

    public async Task<CreateContactResponse> Create(CreateContactRequest request, CancellationToken cancellationToken = default)
        => await Create<CreateContactRequestDto, CreateContactResponse>(request.ToDto(), cancellationToken).ConfigureAwait(false);


    private Uri CreateListUri(ContactsListFilter? filter)
    {
        var uri = ResourceUri;

        if (filter is null)
        {
            return uri;
        }

        if (filter.ListId is not null)
        {
            uri = uri.AppendQueryParameter(ListIdQueryParameter, filter.ListId.Value.ToUriSegment());
        }

        if (filter.SegmentId is not null)
        {
            uri = uri.AppendQueryParameter(SegmentIdQueryParameter, filter.SegmentId.Value.ToUriSegment());
        }

        if (filter.Status is not null && filter.Status != ContactStatus.None)
        {
            uri = uri.AppendQueryParameter(StatusQueryParameter, filter.Status.ToString());
        }

        if (!string.IsNullOrEmpty(filter.Email))
        {
            uri = uri.AppendQueryParameter(EmailQueryParameter, filter.Email);
        }

        if (filter.PerPage is not null)
        {
            uri = uri.AppendQueryParameter(PerPageQueryParameter, filter.PerPage.Value.ToUriSegment());
        }

        if (!string.IsNullOrEmpty(filter.Token))
        {
            uri = uri.AppendQueryParameter(TokenQueryParameter, filter.Token);
        }

        return uri;
    }
}
