namespace Mailtrap.IntegrationTests.ContactSegments;


[TestFixture]
internal sealed class ContactSegmentIntegrationTests
{
    private const string Feature = "ContactSegments";

    private const string TokenQueryParameter = "token";
    private const string PerPageQueryParameter = "per_page";

    private readonly long _accountId;
    private readonly Uri _resourceUri;
    private readonly MailtrapClientOptions _clientConfig;


    public ContactSegmentIntegrationTests()
    {
        var random = TestContext.CurrentContext.Random;

        _accountId = random.NextLong();
        _resourceUri = EndpointsTestConstants.ApiDefaultUrl
            .Append(
                UrlSegmentsTestConstants.ApiRootSegment,
                UrlSegmentsTestConstants.AccountsSegment)
            .Append(_accountId)
            .Append(UrlSegmentsTestConstants.ContactsSegment)
            .Append(UrlSegmentsTestConstants.SegmentsSegment);

        var token = random.GetString();
        _clientConfig = new MailtrapClientOptions(token);
    }


    [Test]
    public async Task GetAll_Success()
    {
        // Arrange
        using var responseContent = await Feature.LoadFileToStringContent();

        using var mockHttp = new MockHttpMessageHandler();
        // No filter sends no query string: an empty parameter name matches the exact, empty query.
        using var clientScope = mockHttp.ConfigureWithQueryAndCreateClient(
            HttpMethod.Get,
            _resourceUri.AbsoluteUri,
            responseContent,
            HttpStatusCode.OK,
            _clientConfig,
            queryParameterName: string.Empty);

        // Act
        var result = await clientScope.Client
            .Account(_accountId)
            .Contacts()
            .Segments()
            .GetAll()
            .ConfigureAwait(false);

        // Assert
        mockHttp.VerifyNoOutstandingExpectation();

        result.Should().NotBeNull();
        result.Data.Should().HaveCount(2);

        var engaged = result.Data[0];
        engaged.Id.Should().Be(12);
        engaged.Name.Should().Be("Engaged Acme customers");
        engaged.CreatedAt.Should().Be(new DateTimeOffset(2026, 11, 20, 10, 15, 30, 123, TimeSpan.Zero));
        engaged.UpdatedAt.Should().Be(new DateTimeOffset(2026, 11, 21, 8, 2, 11, 456, TimeSpan.Zero));
        engaged.Stats.Should().BeNull();
        engaged.Conditions.Should().HaveCount(2);
        engaged.Conditions[0].Should().HaveCount(2);

        var company = engaged.Conditions[0][0];
        company.Name.Should().Be("fields.company");
        company.Operator.Should().Be("ci_contain");
        company.Value.Should().BeOfType<JsonElement>().Which.GetString().Should().Be("acme");

        // The inner conditions of a campaign event come back as raw JSON.
        var campaignEvent = engaged.Conditions[1].Should().ContainSingle().Subject;
        campaignEvent.Name.Should().Be("contact_events");
        var innerConditions = campaignEvent.Value.Should().BeOfType<JsonElement>().Subject;
        innerConditions.GetArrayLength().Should().Be(3);
        innerConditions[1].GetProperty("value").ValueKind.Should().Be(JsonValueKind.Null);
        innerConditions[2].GetProperty("value").GetInt32().Should().Be(30);

        result.Data[1].Conditions.Should().BeEmpty();

        result.Pagination.Should().NotBeNull();
        result.Pagination!.Token.Should().Be(1);
        result.Pagination.PrevToken.Should().BeNull();
        result.Pagination.NextToken.Should().BeNull();
    }

    [Test]
    public async Task GetAll_WithFilter_Success()
    {
        // Arrange
        var filter = new ContactSegmentListFilter
        {
            Token = 2,
            PerPage = 1
        };

        using var responseContent = await Feature.LoadFileToStringContent();

        using var mockHttp = new MockHttpMessageHandler();
        mockHttp
            .Expect(HttpMethod.Get, _resourceUri.AbsoluteUri)
            .WithHeaders("Authorization", $"Bearer {_clientConfig.ApiToken}")
            .WithHeaders("Accept", MimeTypes.Application.Json)
            .WithHeaders("User-Agent", HeaderValues.UserAgent.ToString())
            .WithExactQueryString(new Dictionary<string, string>
            {
                [TokenQueryParameter] = "2",
                [PerPageQueryParameter] = "1"
            })
            .Respond(HttpStatusCode.OK, responseContent);

        var serviceCollection = new ServiceCollection();
        serviceCollection
            .AddMailtrapClient(_clientConfig)
            .ConfigurePrimaryHttpMessageHandler(() => mockHttp);

        using var services = serviceCollection.BuildServiceProvider();
        var client = services.GetRequiredService<IMailtrapClient>();

        // Act
        var result = await client
            .Account(_accountId)
            .Contacts()
            .Segments()
            .GetAll(filter)
            .ConfigureAwait(false);

        // Assert
        mockHttp.VerifyNoOutstandingExpectation();

        result.Data.Should().ContainSingle().Which.Id.Should().Be(13);
        result.Pagination!.Token.Should().Be(2);
        result.Pagination.PrevToken.Should().Be(1);
        result.Pagination.NextToken.Should().BeNull();
    }

    [Test]
    public async Task Create_Success()
    {
        // Arrange
        var request = new CreateContactSegmentRequest("Engaged Acme customers")
        {
            Conditions =
            [
                [
                    new ContactSegmentCondition { Name = "fields.company", Operator = "ci_contain", Value = "acme" },
                    new ContactSegmentCondition { Name = "email", Operator = "ends_with", Value = "@acme.com" }
                ]
            ]
        };

        using var responseContent = await Feature.LoadFileToStringContent();

        using var mockHttp = new MockHttpMessageHandler();
        mockHttp
            .Expect(HttpMethod.Post, _resourceUri.AbsoluteUri)
            .WithHeaders("Authorization", $"Bearer {_clientConfig.ApiToken}")
            .WithHeaders("Accept", MimeTypes.Application.Json)
            .WithHeaders("User-Agent", HeaderValues.UserAgent.ToString())
            // Body must be flat - no "segment" envelope.
            .WithContent(
                "{\"name\":\"Engaged Acme customers\",\"conditions\":[[" +
                "{\"name\":\"fields.company\",\"operator\":\"ci_contain\",\"value\":\"acme\"}," +
                "{\"name\":\"email\",\"operator\":\"ends_with\",\"value\":\"@acme.com\"}]]}")
            .Respond(HttpStatusCode.Created, responseContent);

        var serviceCollection = new ServiceCollection();
        serviceCollection
            .AddMailtrapClient(_clientConfig)
            .ConfigurePrimaryHttpMessageHandler(() => mockHttp);

        using var services = serviceCollection.BuildServiceProvider();
        var client = services.GetRequiredService<IMailtrapClient>();

        // Act
        var result = await client
            .Account(_accountId)
            .Contacts()
            .Segments()
            .Create(request)
            .ConfigureAwait(false);

        // Assert - the created segment must be unwrapped from the "data" envelope.
        mockHttp.VerifyNoOutstandingExpectation();

        result.Should().NotBeNull();
        result.Id.Should().Be(12);
        result.Name.Should().Be("Engaged Acme customers");
        result.Conditions.Should().ContainSingle().Which.Should().HaveCount(2);
        result.Stats.Should().BeNull();
    }

    [Test]
    public async Task Create_WithoutConditions_ShouldNotSendConditions()
    {
        // Arrange
        var request = new CreateContactSegmentRequest("Spring sale audience");

        using var responseContent = await Feature.LoadFileToStringContent(fileName: "Create_Success");

        using var mockHttp = new MockHttpMessageHandler();
        mockHttp
            .Expect(HttpMethod.Post, _resourceUri.AbsoluteUri)
            .WithHeaders("Authorization", $"Bearer {_clientConfig.ApiToken}")
            .WithHeaders("Accept", MimeTypes.Application.Json)
            .WithHeaders("User-Agent", HeaderValues.UserAgent.ToString())
            .WithContent("{\"name\":\"Spring sale audience\"}")
            .Respond(HttpStatusCode.Created, responseContent);

        var serviceCollection = new ServiceCollection();
        serviceCollection
            .AddMailtrapClient(_clientConfig)
            .ConfigurePrimaryHttpMessageHandler(() => mockHttp);

        using var services = serviceCollection.BuildServiceProvider();
        var client = services.GetRequiredService<IMailtrapClient>();

        // Act
        await client
            .Account(_accountId)
            .Contacts()
            .Segments()
            .Create(request)
            .ConfigureAwait(false);

        // Assert
        mockHttp.VerifyNoOutstandingExpectation();
    }

    [Test]
    public async Task Create_ShouldFailValidation_WhenNameIsNotValid([Values(0, 256)] int length)
    {
        // Arrange
        var request = new CreateContactSegmentRequest
        {
            Name = TestContext.CurrentContext.Random.GetString(length)
        };

        using var mockHttp = new MockHttpMessageHandler();
        var mockedRequest = mockHttp
            .Expect(HttpMethod.Post, _resourceUri.AbsoluteUri)
            .Respond(HttpStatusCode.UnprocessableContent);

        var serviceCollection = new ServiceCollection();
        serviceCollection
            .AddMailtrapClient(_clientConfig)
            .ConfigurePrimaryHttpMessageHandler(() => mockHttp);

        using var services = serviceCollection.BuildServiceProvider();
        var client = services.GetRequiredService<IMailtrapClient>();

        // Act
        var act = () => client
            .Account(_accountId)
            .Contacts()
            .Segments()
            .Create(request);

        // Assert
        await act.Should().ThrowAsync<RequestValidationException>();

        mockHttp.GetMatchCount(mockedRequest).Should().Be(0);
    }

    [Test]
    public async Task GetDetails_Success()
    {
        // Arrange
        var segmentId = 12;

        using var responseContent = await Feature.LoadFileToStringContent();

        using var mockHttp = new MockHttpMessageHandler();
        using var clientScope = mockHttp.ConfigureAndCreateClient(
            HttpMethod.Get,
            _resourceUri.Append(segmentId).AbsoluteUri,
            responseContent,
            HttpStatusCode.OK,
            _clientConfig);

        // Act
        var result = await clientScope.Client
            .Account(_accountId)
            .Contacts()
            .Segment(segmentId)
            .GetDetails()
            .ConfigureAwait(false);

        // Assert - the segment must be unwrapped from the "data" envelope, with its counts.
        mockHttp.VerifyNoOutstandingExpectation();

        result.Should().NotBeNull();
        result.Id.Should().Be(segmentId);
        result.Name.Should().Be("Engaged Acme customers");
        result.Conditions.Should().ContainSingle();
        result.Stats.Should().NotBeNull();
        result.Stats!.ContactsCount.Should().Be(340);
        result.Stats.SubscribedContactsCount.Should().Be(310);
    }

    [Test]
    public async Task GetDetails_NotFound()
    {
        // Arrange
        var segmentId = 404;

        using var responseContent = await Feature.LoadFileToStringContent();

        using var mockHttp = new MockHttpMessageHandler();
        using var clientScope = mockHttp.ConfigureAndCreateClient(
            HttpMethod.Get,
            _resourceUri.Append(segmentId).AbsoluteUri,
            responseContent,
            HttpStatusCode.NotFound,
            _clientConfig);

        // Act
        var act = () => clientScope.Client
            .Account(_accountId)
            .Contacts()
            .Segment(segmentId)
            .GetDetails();

        // Assert
        await act.Should()
            .ThrowAsync<HttpRequestFailedException>()
            .Where(ex => ex.StatusCode == HttpStatusCode.NotFound);

        mockHttp.VerifyNoOutstandingExpectation();
    }

    [Test]
    public async Task Update_Success()
    {
        // Arrange
        var segmentId = 12;
        var request = new UpdateContactSegmentRequest
        {
            Name = "Acme customers"
        };

        using var responseContent = await Feature.LoadFileToStringContent();

        using var mockHttp = new MockHttpMessageHandler();
        mockHttp
            .Expect(HttpMethodEx.Patch, _resourceUri.Append(segmentId).AbsoluteUri)
            .WithHeaders("Authorization", $"Bearer {_clientConfig.ApiToken}")
            .WithHeaders("Accept", MimeTypes.Application.Json)
            .WithHeaders("User-Agent", HeaderValues.UserAgent.ToString())
            // Conditions left out of the request must not be sent, not even as null.
            .WithContent("{\"name\":\"Acme customers\"}")
            .Respond(HttpStatusCode.OK, responseContent);

        var serviceCollection = new ServiceCollection();
        serviceCollection
            .AddMailtrapClient(_clientConfig)
            .ConfigurePrimaryHttpMessageHandler(() => mockHttp);

        using var services = serviceCollection.BuildServiceProvider();
        var client = services.GetRequiredService<IMailtrapClient>();

        // Act
        var result = await client
            .Account(_accountId)
            .Contacts()
            .Segment(segmentId)
            .Update(request)
            .ConfigureAwait(false);

        // Assert
        mockHttp.VerifyNoOutstandingExpectation();

        result.Name.Should().Be("Acme customers");
        result.Conditions.Should().ContainSingle();
    }

    [Test]
    public async Task Update_WithEmptyConditions_Success()
    {
        // Arrange
        var segmentId = 12;
        var request = new UpdateContactSegmentRequest
        {
            Conditions = []
        };

        using var responseContent = await Feature.LoadFileToStringContent();

        using var mockHttp = new MockHttpMessageHandler();
        mockHttp
            .Expect(HttpMethodEx.Patch, _resourceUri.Append(segmentId).AbsoluteUri)
            .WithHeaders("Authorization", $"Bearer {_clientConfig.ApiToken}")
            .WithHeaders("Accept", MimeTypes.Application.Json)
            .WithHeaders("User-Agent", HeaderValues.UserAgent.ToString())
            // An empty list removes all conditions, so it must be sent.
            .WithContent("{\"conditions\":[]}")
            .Respond(HttpStatusCode.OK, responseContent);

        var serviceCollection = new ServiceCollection();
        serviceCollection
            .AddMailtrapClient(_clientConfig)
            .ConfigurePrimaryHttpMessageHandler(() => mockHttp);

        using var services = serviceCollection.BuildServiceProvider();
        var client = services.GetRequiredService<IMailtrapClient>();

        // Act
        var result = await client
            .Account(_accountId)
            .Contacts()
            .Segment(segmentId)
            .Update(request)
            .ConfigureAwait(false);

        // Assert
        mockHttp.VerifyNoOutstandingExpectation();

        result.Conditions.Should().BeEmpty();
    }

    [Test]
    public async Task Update_Unprocessable()
    {
        // Arrange
        var segmentId = 12;
        var request = new UpdateContactSegmentRequest
        {
            Name = "Spring sale audience",
            Conditions =
            [
                [new ContactSegmentCondition { Name = "email", Operator = "greater_than", Value = 1 }]
            ]
        };

        using var responseContent = await Feature.LoadFileToStringContent();

        using var mockHttp = new MockHttpMessageHandler();
        using var clientScope = mockHttp.ConfigureAndCreateClient(
            HttpMethodEx.Patch,
            _resourceUri.Append(segmentId).AbsoluteUri,
            responseContent,
            HttpStatusCode.UnprocessableContent,
            _clientConfig,
            request);

        // Act
        var act = () => clientScope.Client
            .Account(_accountId)
            .Contacts()
            .Segment(segmentId)
            .Update(request);

        // Assert - the API error says which group and condition is wrong.
        await act.Should()
            .ThrowAsync<HttpRequestFailedException>()
            .Where(ex => ex.StatusCode == HttpStatusCode.UnprocessableContent)
            .WithMessage("*has already been taken*")
            .WithMessage("*group 1, condition 2: operator is not allowed for this field*");

        mockHttp.VerifyNoOutstandingExpectation();
    }

    [Test]
    public async Task Delete_Success()
    {
        // Arrange
        var segmentId = TestContext.CurrentContext.Random.NextLong();

        using var mockHttp = new MockHttpMessageHandler();
        mockHttp
            .Expect(HttpMethod.Delete, _resourceUri.Append(segmentId).AbsoluteUri)
            .WithHeaders("Authorization", $"Bearer {_clientConfig.ApiToken}")
            .WithHeaders("Accept", MimeTypes.Application.Json)
            .WithHeaders("User-Agent", HeaderValues.UserAgent.ToString())
            .Respond(HttpStatusCode.NoContent);

        var serviceCollection = new ServiceCollection();
        serviceCollection
            .AddMailtrapClient(_clientConfig)
            .ConfigurePrimaryHttpMessageHandler(() => mockHttp);

        using var services = serviceCollection.BuildServiceProvider();
        var client = services.GetRequiredService<IMailtrapClient>();

        // Act
        await client
            .Account(_accountId)
            .Contacts()
            .Segment(segmentId)
            .Delete()
            .ConfigureAwait(false);

        // Assert
        mockHttp.VerifyNoOutstandingExpectation();
    }

    [Test]
    public async Task Delete_Unprocessable()
    {
        // Arrange
        var segmentId = 12;

        using var responseContent = await Feature.LoadFileToStringContent();

        using var mockHttp = new MockHttpMessageHandler();
        using var clientScope = mockHttp.ConfigureAndCreateClient(
            HttpMethod.Delete,
            _resourceUri.Append(segmentId).AbsoluteUri,
            responseContent,
            HttpStatusCode.UnprocessableContent,
            _clientConfig);

        // Act
        var act = () => clientScope.Client
            .Account(_accountId)
            .Contacts()
            .Segment(segmentId)
            .Delete();

        // Assert
        await act.Should()
            .ThrowAsync<HttpRequestFailedException>()
            .Where(ex => ex.StatusCode == HttpStatusCode.UnprocessableContent)
            .WithMessage("*no ongoing email campaigns*");

        mockHttp.VerifyNoOutstandingExpectation();
    }
}
