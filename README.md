![Mailtrap](assets/img/mailtrap-logo.svg)

[![GitHub Package Version](https://img.shields.io/github/v/release/mailtrap/mailtrap-dotnet?label=GitHub%20Packages)](https://github.com/orgs/mailtrap/packages/nuget/package/Mailtrap)
[![CI](https://github.com/mailtrap/mailtrap-dotnet/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/mailtrap/mailtrap-dotnet/actions/workflows/build.yml)
[![License](https://img.shields.io/badge/License-MIT-blue.svg)](https://github.com/mailtrap/mailtrap-dotnet/blob/main/LICENSE.md)

# Official Mailtrap .NET Client
Welcome to the official [Mailtrap](https://mailtrap.io/) .NET Client repository.  
This client allows you to quickly and easily integrate your .NET application with **v2.0** of the [Mailtrap API](https://api-docs.mailtrap.io/docs/mailtrap-api-docs/5tjdeg9545058-mailtrap-api).

---

## Prerequisites

To get the most out of this official Mailtrap.io .NET SDK:

- [Create a Mailtrap account](https://mailtrap.io/signup)
- [Verify your domain](https://mailtrap.io/sending/domains)
- Obtain [API token](https://mailtrap.io/api-tokens)
- Please ensure your project targets a .NET implementation that supports [.NET Standard 2.0](https://dotnet.microsoft.com/platform/dotnet-standard#versions) specification.

---

## Installation

The Mailtrap .NET client packages are available through GitHub Packages.

To add the GitHub Packages source to your NuGet configuration it is required to [authenticate to GitHub Packages](https://docs.github.com/en/packages/working-with-a-github-packages-registry/working-with-the-nuget-registry#authenticating-to-github-packages).

```bash
dotnet nuget add source https://nuget.pkg.github.com/mailtrap/index.json --name github-mailtrap --username GITHUB_USERNAME --password GITHUB_PAT --store-password-in-clear-text
```

Replace GITHUB_USERNAME with the username to be used when connecting to an authenticated source.

Replace GITHUB_PAT with the personal access token that is granted at least `read:packages` scope.

Then add the Mailtrap package:

```bash
dotnet add package Mailtrap -v 3.11.0 -s github-mailtrap
```

Optionally, you can add the Mailtrap.Abstractions package:

```bash
dotnet add package Mailtrap.Abstractions -v 3.11.0 -s github-mailtrap
```

---

## Framework tools integration

If you are using a framework such as .NET Core, you can integrate the Mailtrap client easily through dependency injection:

```csharp
using Mailtrap;

hostBuilder.ConfigureServices((context, services) =>
{
    services.AddMailtrapClient(options =>
    {
        // Definitely, hardcoding a token isn't a good idea.
        // This example uses it for simplicity, but in real-world scenarios
        // you should consider more secure approaches for storing secrets.
            
        // Environment variables can be an option, as well as other solutions:
        // https://learn.microsoft.com/aspnet/core/security/app-secrets
        // or https://learn.microsoft.com/aspnet/core/security/key-vault-configuration
        options.ApiToken = "<API_TOKEN>";
    });
});
```

This automatically registers an `IMailtrapClient` instance for injection.

---

## Usage

### Minimal usage (Sending)

The simplest way to send an email with only the required parameters:

```csharp
using Mailtrap;
using Mailtrap.Emails.Requests;
using Mailtrap.Emails.Responses;

try
{
    var apiToken = "<API-TOKEN>";
    using var mailtrapClientFactory = new MailtrapClientFactory(apiToken);
    IMailtrapClient mailtrapClient = mailtrapClientFactory.CreateClient();
    SendEmailRequest request = SendEmailRequest
        .Create()
        .From("hello@demomailtrap.co", "Mailtrap Test")
        .To("world@demomailtrap.co")
        .Subject("You are awesome!")
        .Text("Congrats for sending test email with Mailtrap!");
    SendEmailResponse? response = await mailtrapClient
        .Email()
        .Send(request);
}
catch (MailtrapException mtex)
{
    // handle Mailtrap API specific exceptions
}
catch (OperationCanceledException ocex)
{
    // handle cancellation
}
catch (Exception ex)
{
    // handle other exceptions
}  
```

### Sending - Sandbox vs Production

Mailtrap allows you to switch between sandbox and production sending environments easily.

**Difference:** In sandbox mode, you use `.Sandbox(sandboxId)` instead of `.Email()`, and provide a `sandboxId`.

```csharp
var apiToken = "<API-TOKEN>";
var sandboxId = <SANDBOX-ID>; // Only needed for sandbox
using var mailtrapClientFactory = new MailtrapClientFactory(apiToken);
IMailtrapClient mailtrapClient = mailtrapClientFactory.CreateClient();

SendEmailRequest request = SendEmailRequest
    .Create()
    .From("hello@demomailtrap.co", "Mailtrap Test")
    .To("world@demomailtrap.co")
    .Subject("You are awesome!")
    .Text("Congrats for sending test email with Mailtrap!");

SendEmailResponse? response = await mailtrapClient
    .Sandbox(sandboxId)
    .Send(request);
```

This allows you to validate sending logic without delivering actual emails to production recipients.

### Bulk stream example

Bulk stream sending differs only by using `.Bulk()` instead of `.Email()`:

```csharp
SendEmailResponse? response = await mailtrapClient
    .Bulk()
    .Send(request);
```

This enables optimized delivery for large batches of transactional or marketing messages.

### Full-featured example of Sending

A more advanced example showing full email sending features, including templates, attachments, and validation:

```csharp
using System.Net.Mime;
using Mailtrap;
using Mailtrap.Core.Models;
using Mailtrap.Core.Validation;
using Mailtrap.Emails.Requests;
using Mailtrap.Emails.Responses;

try
{
    var apiToken = "<API-TOKEN>";
    using var mailtrapClientFactory = new MailtrapClientFactory(apiToken);
    IMailtrapClient mailtrapClient = mailtrapClientFactory.CreateClient();

    SendEmailResponse? response = await SendEmailAsync(mailtrapClient, FullyFeaturedRequest());
    Console.Out.Write(response);

    response = await SendEmailAsync(mailtrapClient, TemplateBasedRequest());
    Console.Out.Write(response);
}
catch (Exception ex)
{
    await Console.Out.WriteAsync("An error occurred while sending email: " + ex.ToString());
    return;
}

private static async Task<SendEmailResponse?> SendEmailAsync(IMailtrapClient mailtrapClient, SendEmailRequest request)
{
    ArgumentNullException.ThrowIfNull(mailtrapClient);
    ArgumentNullException.ThrowIfNull(request);

    ValidationResult validationResult = request.Validate();
    if (!validationResult.IsValid)
    {
        // Malformed email request, use validationResult to get errors
        return null;
    }

    return await mailtrapClient.Email().Send(request);
}

private static SendEmailRequest FullyFeaturedRequest()
{
    return SendEmailRequest
        .Create()
        .From("john.doe@demomailtrap.com", "John Doe")
        .ReplyTo("reply@example.com")
        .Category("Your Category")
        .To("hero.bill@galaxy.net")
        .Cc("star.lord@galaxy.net")
        .Bcc("noreply@example.com")
        .Subject("Invitation to Earth")
        .Text("Dear Bill,\n\nIt will be a great pleasure to see you on our blue planet next weekend.\n\nBest regards, John.")
        .Html(
            @"<html>
                <body>
                    <p><br>Hey!</br>
                    Learn the best practices of building HTML emails and play with ready-to-go templates.</p>
                    <p><a href=""https://mailtrap.io/blog/build-html-email/""> Mailtrap's Guide on How to Build HTML Email</a> is live on our blog</p>
                    <img src=""cid:logo"">
                </body>
            </html>"
        )
        .Header("X-Message-Source", "domain.com") // Custom email headers (optional)
        .CustomVariable("user_id", "45982")
        .CustomVariable("batch_id", "PSJ-12")
        .Attach(
            content: Convert.ToBase64String(File.ReadAllBytes("./preview.pdf")),
            fileName: "preview.pdf",
            disposition: DispositionType.Attachment,
            mimeType: MediaTypeNames.Application.Pdf
        );
}

private static SendEmailRequest TemplateBasedRequest()
{
    return SendEmailRequest
        .Create()
        .From("example@your-domain-here.com", "Mailtrap Test")
        .ReplyTo("reply@your-domain-here.com")
        .To("example@gmail.com", "Jon")
        .Template("bfa432fd-0000-0000-0000-8493da283a69")
        .TemplateVariables(new Dictionary<string, object>
        {
            { "user_name", "Jon Bush" },
            { "next_step_link", "https://mailtrap.io/" },
            { "get_started_link", "https://mailtrap.io/" },
            { "onboarding_video_link", "some_video_link" },
            { "company", new Dictionary<string, object>
                {
                    { "name", "Best Company" },
                    { "address", "Its Address" }
                }
            },
            { "products", new object[]
                {
                    new Dictionary<string, object> { { "name", "Product 1" }, { "price", 100 } },
                    new Dictionary<string, object> { { "name", "Product 2" }, { "price", 200 } }
                }
            },
            { "isBool", true },
            { "int", 123 }
        });
}
```

## Supported functionality & Examples

### Email API/SMTP

- Send an email (Transactional and Bulk streams) – [`examples/Mailtrap.Example.Email.Send`](examples/Mailtrap.Example.Email.Send/)
- Send an email with a template – [`examples/Mailtrap.Example.Email.Send`](examples/Mailtrap.Example.Email.Send/)
- Send emails with attachments – [`examples/Mailtrap.Example.Email.Send`](examples/Mailtrap.Example.Email.Send/)
- Batch send (Transactional and Bulk streams) – [`examples/Mailtrap.Example.Email.BatchSend`](examples/Mailtrap.Example.Email.BatchSend/)
- Domain management, settings and company info – [`examples/Mailtrap.Example.Domain`](examples/Mailtrap.Example.Domain/)
- Suppressions management, including topic unsubscriptions – [`examples/Mailtrap.Example.Suppression`](examples/Mailtrap.Example.Suppression/)
- Tracking opt-outs management – [`examples/Mailtrap.Example.TrackingOptOut`](examples/Mailtrap.Example.TrackingOptOut/)
- Email logs (list with filters and pagination; get message details with events, including subscription topic events) – [`examples/Mailtrap.Example.EmailLogs`](examples/Mailtrap.Example.EmailLogs/)
- Email sending statistics – [`examples/Mailtrap.Example.Stats`](examples/Mailtrap.Example.Stats/)
- Webhooks management, including campaigns webhooks – [`examples/Mailtrap.Example.Webhooks`](examples/Mailtrap.Example.Webhooks/)
- Verifying webhook signatures – [`examples/Mailtrap.Example.WebhookSignature`](examples/Mailtrap.Example.WebhookSignature/)

### Inbound Email

- Inbound folders, inboxes, forward rules, messages, and threads (CRUD, pagination, thread search, reply/reply-all/forward) – [`examples/Mailtrap.Example.Inbound`](examples/Mailtrap.Example.Inbound/)

### Email Sandbox

- Send an email – [`examples/Mailtrap.Example.Email.Send`](examples/Mailtrap.Example.Email.Send/)
- Send an email with a template – [`examples/Mailtrap.Example.Email.Send`](examples/Mailtrap.Example.Email.Send/)
- Message management – [`examples/Mailtrap.Example.SandboxMessage`](examples/Mailtrap.Example.SandboxMessage/)
- Attachments in sandbox messages – [`examples/Mailtrap.Example.Attachment`](examples/Mailtrap.Example.Attachment/)
- Sandbox management – [`examples/Mailtrap.Example.Sandbox`](examples/Mailtrap.Example.Sandbox/)
- Project management – [`examples/Mailtrap.Example.Project`](examples/Mailtrap.Example.Project/)

### Email Marketing

- Email campaigns management (CRUD, lifecycle actions, subscription topic, and statistics) – [`examples/Mailtrap.Example.EmailCampaigns`](examples/Mailtrap.Example.EmailCampaigns/)
- Email Marketing statistics (campaigns and automations) – [`examples/Mailtrap.Example.MarketingStats`](examples/Mailtrap.Example.MarketingStats/)
- Subscription topics (list and get) – [`examples/Mailtrap.Example.SubscriptionTopics`](examples/Mailtrap.Example.SubscriptionTopics/)

### Contacts Management

- Contacts management (list with filters and pagination, CRUD), including subscription topic preferences – [`examples/Mailtrap.Example.Contact`](examples/Mailtrap.Example.Contact/)
- Contact lists management – [`examples/Mailtrap.Example.ContactLists`](examples/Mailtrap.Example.ContactLists/)
- Contact segments management (CRUD with conditions and contact counts) – [`examples/Mailtrap.Example.ContactSegments`](examples/Mailtrap.Example.ContactSegments/)
- Contact fields management – [`examples/Mailtrap.Example.ContactFields`](examples/Mailtrap.Example.ContactFields/)
- Contact import management, including subscription topic preferences – [`examples/Mailtrap.Example.ContactImports`](examples/Mailtrap.Example.ContactImports/)
- Contact export management – [`examples/Mailtrap.Example.ContactExports`](examples/Mailtrap.Example.ContactExports/)
- Contact events management – [`examples/Mailtrap.Example.ContactEvents`](examples/Mailtrap.Example.ContactEvents/)

### General

- Templates management (experimental) – [`examples/Mailtrap.Example.Templates`](examples/Mailtrap.Example.Templates/)
- Email Templates management – [`examples/Mailtrap.Example.EmailTemplates`](examples/Mailtrap.Example.EmailTemplates/)
- Account access management – [`examples/Mailtrap.Example.AccountAccess`](examples/Mailtrap.Example.AccountAccess/)
- Permissions management – [`examples/Mailtrap.Example.Permissions`](examples/Mailtrap.Example.Permissions/)
- Accounts management – [`examples/Mailtrap.Example.Account`](examples/Mailtrap.Example.Account/)
- Sub accounts management – [`examples/Mailtrap.Example.SubAccount`](examples/Mailtrap.Example.SubAccount/)
- API tokens management – [`examples/Mailtrap.Example.ApiTokens`](examples/Mailtrap.Example.ApiTokens/)
- Billing information – [`examples/Mailtrap.Example.Billing`](examples/Mailtrap.Example.Billing/)
- Comprehensive API Usage – [`examples/Mailtrap.Example.ApiUsage`](examples/Mailtrap.Example.ApiUsage/)

### Configuration & Setup

- Dependency Injection – [`examples/Mailtrap.Example.DependencyInjection`](examples/Mailtrap.Example.DependencyInjection/)
- Factory Pattern – [`examples/Mailtrap.Example.Factory`](examples/Mailtrap.Example.Factory/)

Each example includes detailed comments and demonstrates best practices for error handling, configuration, and resource management.

## Renamed APIs

Email Sandbox inboxes are now called **sandboxes**, and sending domains are now called **domains**.
The old members still work, but they are marked `[Obsolete]` and will be removed in a future major release:

| Old (deprecated)                           | New                                       |
|--------------------------------------------|-------------------------------------------|
| `IMailtrapClient.Test(inboxId)`            | `IMailtrapClient.Sandbox(sandboxId)`      |
| `IMailtrapClient.BatchTest(inboxId)`       | `IMailtrapClient.BatchSandbox(sandboxId)` |
| `IAccountResource.Inboxes()`               | `IAccountResource.Sandboxes()`            |
| `IAccountResource.Inbox(inboxId)`          | `IAccountResource.Sandbox(sandboxId)`     |
| `IAccountResource.SendingDomains()`        | `IAccountResource.Domains()`              |
| `IAccountResource.SendingDomain(domainId)` | `IAccountResource.Domain(domainId)`       |
| `MailtrapClientOptions.InboxId`            | `MailtrapClientOptions.SandboxId`         |

- The `InboxId` configuration key still binds to `SandboxId`. When a configuration section has both keys, `SandboxId` wins.
- In a project that treats warnings as errors, calls to the old members fail the build with `CS0618`. Switch them to the new names.
- Model, request and resource types (`Inbox`, `IInboxResource`, `SendingDomain`, `ISendingDomainResource` and so on) and their namespaces keep their names until the next major release.
- Inbound Email inboxes keep their names.

---

## Documentation
Please visit [Documentation Portal](https://mailtrap.github.io/mailtrap-dotnet/) for detailed setup, configuration and usage instructions.

## Contributing
We believe in the power of OSS and welcome any contributions to the library on [GitHub](https://github.com/mailtrap/mailtrap-dotnet).
Please refer to [Contributing Guide](CONTRIBUTING.md) for details.
This project is intended to be a safe, welcoming space for collaboration, and contributors are expected to adhere to the [code of conduct](CODE_OF_CONDUCT.md).

## License
The package is available as open source under the terms of the [MIT License](https://opensource.org/licenses/MIT).

## Code of Conduct

Everyone interacting in the Mailtrap project's codebases, issue trackers, chat rooms and mailing lists is expected to follow the [code of conduct](CODE_OF_CONDUCT.md).
