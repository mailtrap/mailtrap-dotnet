using Mailtrap;
using Mailtrap.Accounts;
using Mailtrap.Contacts;
using Mailtrap.Contacts.Models;
using Mailtrap.Contacts.Requests;
using Mailtrap.Contacts.Responses;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;


HostApplicationBuilder hostBuilder = Host.CreateApplicationBuilder(args);

IConfigurationSection config = hostBuilder.Configuration.GetSection("Mailtrap");

hostBuilder.Services.AddMailtrapClient(config);

using IHost host = hostBuilder.Build();

ILogger<Program> logger = host.Services.GetRequiredService<ILogger<Program>>();
IMailtrapClient mailtrapClient = host.Services.GetRequiredService<IMailtrapClient>();

try
{
    var accountId = 12345;
    IAccountResource accountResource = mailtrapClient.Account(accountId);

    var contactEmail = "example@mailtrap.io";

    // Get resource for contacts collection
    IContactCollectionResource contactsResource = accountResource.Contacts();

    // List the subscribed contacts, two pages of 25
    await ListSubscribedContacts(logger, contactsResource);

    // Find contacts by email (case-insensitive substring match)
    ContactPage contactsByEmail = await contactsResource.GetAll(new ContactsListFilter { Email = contactEmail });

    Contact? contact = contactsByEmail.Data
        .FirstOrDefault(p => string.Equals(p.Email, contactEmail, StringComparison.OrdinalIgnoreCase));


    if (contact is null)
    {
        logger.LogWarning("No contact found. Creating.");

        // Create contact
        var createContactRequest = new CreateContactRequest(contactEmail);
        createContactRequest.Fields.Add("first_name", "John");
        createContactRequest.Fields.Add("last_name", "Doe");
        CreateContactResponse createContactResponse = await contactsResource.Create(createContactRequest);
        contact = createContactResponse.Contact;
    }
    else
    {
        logger.LogInformation("Contact found.");
    }

    // Get resource for specific contact
    IContactResource contactResource = accountResource.Contact(contact.Id);

    // Get details
    ContactResponse contactResponse = await contactResource.GetDetails();
    Contact contactDetails = contactResponse.Contact;
    logger.LogInformation("Contact: {Contact}", contactDetails);

    // Update contact details
    var updateContactRequest = new UpdateContactRequest("test@mailtrap.io");

    // Unsubscribe the contact from one subscription topic on one sending domain.
    // Pairs of topic and domain left out keep their status.
    // The contact's own entries are pairs the API accepts; none when topic preferences are not available.
    ContactSubscriptionTopic? topicPreference = contactDetails.SubscriptionTopics?.FirstOrDefault();
    if (topicPreference is not null)
    {
        updateContactRequest.SubscriptionTopics = [topicPreference with { Status = ContactStatus.Unsubscribed }];
    }

    UpdateContactResponse updateContactResponse = await contactResource.Update(updateContactRequest);
    Contact updatedContact = updateContactResponse.Contact;
    logger.LogInformation("Updated Contact: {Contact}", updatedContact);

    // Null when topic preferences are not available for the account, even one with topics,
    // or when they couldn't be read this time; empty when the account has no topics yet.
    foreach (ContactSubscriptionTopic preference in updatedContact.SubscriptionTopics ?? [])
    {
        logger.LogInformation("Topic {TopicId} on domain {DomainId}: {Status}",
            preference.SubscriptionTopicId, preference.DomainId, preference.Status);
    }

    // Delete contact
    // Beware that contact resource becomes invalid after deletion and should not be used anymore
    await contactResource.Delete();
    logger.LogInformation("Contact Deleted.");
}
catch (Exception ex)
{
    logger.LogError(ex, "An error occurred during API call.");
    Environment.FailFast(ex.Message);
    throw;
}

internal sealed partial class Program
{
    // Kept outside the top-level statements to stay within the CA1506 coupling limit.
    private static async Task ListSubscribedContacts(
        ILogger logger,
        IContactCollectionResource contactsResource)
    {
        // Set SegmentId to list only the contacts of one contact segment.
        // Mailtrap.Example.ContactSegments does that for the segment it creates.
        var filter = new ContactsListFilter
        {
            Status = ContactStatus.Subscribed,
            PerPage = 25
        };
        ContactPage page = await contactsResource.GetAll(filter);
        logger.LogInformation("Fetched {Count} subscribed contact(s).", page.Data.Count);

        // Pagination is cursor based: pass the returned token back to get the next page
        if (page.Pagination?.NextToken is not null)
        {
            ContactPage nextPage = await contactsResource.GetAll(filter with { Token = page.Pagination.NextToken });
            logger.LogInformation("Fetched {Count} more contact(s).", nextPage.Data.Count);
        }
    }
}
