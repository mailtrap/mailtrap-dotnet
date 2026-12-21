using System.Net;

using Mailtrap;
using Mailtrap.Accounts;
using Mailtrap.Contacts;
using Mailtrap.Contacts.Models;
using Mailtrap.ContactSegments;
using Mailtrap.ContactSegments.Models;
using Mailtrap.ContactSegments.Requests;
using Mailtrap.Core.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;


HostApplicationBuilder hostBuilder = Host.CreateApplicationBuilder(args);

hostBuilder.Services.AddMailtrapClient(hostBuilder.Configuration.GetSection("Mailtrap"));

using IHost host = hostBuilder.Build();

ILogger<Program> logger = host.Services.GetRequiredService<ILogger<Program>>();
IMailtrapClient mailtrapClient = host.Services.GetRequiredService<IMailtrapClient>();

try
{
    var accountId = 12345;
    IAccountResource accountResource = mailtrapClient.Account(accountId);

    // Get resource for contacts collection
    IContactCollectionResource contactsResource = accountResource.Contacts();

    // Get resource for contact segments collection
    IContactSegmentCollectionResource segmentsResource = contactsResource.Segments();

    // List contact segments (paginated, oldest first, without contact counts)
    ContactSegmentList page = await segmentsResource.GetAll(new ContactSegmentListFilter { PerPage = 50 });
    logger.LogInformation("Fetched {Count} contact segment(s). Next page token: {NextToken}.",
        page.Data.Count, page.Pagination?.NextToken);

    // Create a contact segment with one group of conditions.
    // A contact matches when it matches every condition of at least one group.
    // See the Contact Segments section of the API docs for the fields, operators and values.
    var createRequest = new CreateContactSegmentRequest("Acme customers")
    {
        Conditions =
        [
            [
                new ContactSegmentCondition { Name = "email", Operator = "ends_with", Value = "@acme.com" },
                new ContactSegmentCondition { Name = "created_at", Operator = "within_last_day", Value = 30 }
            ]
        ]
    };
    ContactSegment segment = await segmentsResource.Create(createRequest);
    logger.LogInformation("Created contact segment {Id} '{Name}'.", segment.Id, segment.Name);

    // Get resource for specific contact segment
    IContactSegmentResource segmentResource = contactsResource.Segment(segment.Id);

    // Get details, with the contact counts worked out at request time
    ContactSegment details = await segmentResource.GetDetails();
    logger.LogInformation("Segment '{Name}' matches {ContactsCount} contact(s), {SubscribedCount} of them subscribed.",
        details.Name, details.Stats?.ContactsCount, details.Stats?.SubscribedContactsCount);

    // List the subscribed contacts that match the segment
    var contactsFilter = new ContactsListFilter { SegmentId = segment.Id, Status = ContactStatus.Subscribed };
    ContactPage contacts = await contactsResource.GetAll(contactsFilter);
    logger.LogInformation("Fetched {Count} subscribed contact(s) of the segment.", contacts.Data.Count);

    // Update only the name: the conditions stay as they are
    var renameRequest = new UpdateContactSegmentRequest { Name = "Acme customers (last 30 days)" };
    ContactSegment renamed = await segmentResource.Update(renameRequest);
    logger.LogInformation("Renamed contact segment to '{Name}', {GroupCount} condition group(s) kept.",
        renamed.Name, renamed.Conditions.Count);

    // Remove all conditions with an empty list
    var clearRequest = new UpdateContactSegmentRequest { Conditions = [] };
    ContactSegment cleared = await segmentResource.Update(clearRequest);
    logger.LogInformation("Contact segment now has {GroupCount} condition group(s).", cleared.Conditions.Count);

    // Delete contact segment
    // Beware that contact segment resource becomes invalid after deletion and should not be used anymore
    await segmentResource.Delete();
    logger.LogInformation("Contact segment deleted.");
}
catch (HttpRequestFailedException ex) when (ex.StatusCode == HttpStatusCode.UnprocessableContent)
{
    // The API rejects a taken name or invalid conditions, and its message says
    // which group and condition is wrong, for example "group 1, condition 2: ...".
    logger.LogError(ex, "The API rejected the request.");
    Environment.ExitCode = 1;
    return;
}
catch (Exception ex)
{
    logger.LogError(ex, "An error occurred during API call.");
    Environment.ExitCode = 1;
    return;
}
