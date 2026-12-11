namespace Mailtrap.UnitTests.ContactSegments.Requests;


[TestFixture]
internal sealed class CreateContactSegmentRequestTests
{
    [Test]
    public void Constructor_ShouldThrowArgumentNullException_WhenNameIsNull()
    {
        var act = () => new CreateContactSegmentRequest(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Constructor_ShouldThrowArgumentNullException_WhenNameIsEmpty()
    {
        var act = () => new CreateContactSegmentRequest(string.Empty);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Constructor_ShouldInitializeFieldsCorrectly()
    {
        // Arrange
        var name = TestContext.CurrentContext.Random.GetString(5);

        // Act
        var request = new CreateContactSegmentRequest(name);

        // Assert
        request.Name.Should().Be(name);
        request.Conditions.Should().BeNull();
    }

    [Test]
    public void Validate_ShouldFail_WhenProvidedNameLengthIsInvalid([Values(256)] int length)
    {
        // Arrange
        var name = TestContext.CurrentContext.Random.GetString(length);
        var request = new CreateContactSegmentRequest(name);

        // Act
        var result = request.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
    }

    [Test]
    public void Validate_ShouldNotCheckConditions()
    {
        // Arrange - the API checks conditions, so the SDK lets any of them through.
        var request = new CreateContactSegmentRequest("Engaged Acme customers")
        {
            Conditions =
            [
                [new ContactSegmentCondition { Name = "unknown_field", Operator = "unknown_operator" }],
                []
            ]
        };

        // Act
        var result = request.Validate();

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Test]
    public void Serialize_ShouldProduceFlatBodyWithConditions()
    {
        // Arrange
        var request = new CreateContactSegmentRequest("Engaged Acme customers")
        {
            Conditions =
            [
                [
                    new ContactSegmentCondition { Name = "fields.company", Operator = "ci_contain", Value = "acme" },
                    new ContactSegmentCondition { Name = "list_ids", Operator = "equal", Value = new List<long> { 3229 } }
                ],
                [
                    new ContactSegmentCondition
                    {
                        Name = "contact_events",
                        Operator = "nested_contain",
                        Value = new List<ContactSegmentCondition>
                        {
                            new() { Name = "event_type", Operator = "equal", Value = "open" },
                            new() { Name = "campaign_id", Operator = "optional_equal", Value = null },
                            new() { Name = "created_at", Operator = "within_last_day", Value = 30 }
                        }
                    }
                ]
            ]
        };

        // Act
        var json = JsonSerializer.Serialize(request, MailtrapJsonSerializerOptions.Default);

        // Assert - the body must be flat, and a null value must be sent as null.
        json.Should().Be(
            "{\"name\":\"Engaged Acme customers\",\"conditions\":[" +
            "[{\"name\":\"fields.company\",\"operator\":\"ci_contain\",\"value\":\"acme\"}," +
            "{\"name\":\"list_ids\",\"operator\":\"equal\",\"value\":[3229]}]," +
            "[{\"name\":\"contact_events\",\"operator\":\"nested_contain\",\"value\":[" +
            "{\"name\":\"event_type\",\"operator\":\"equal\",\"value\":\"open\"}," +
            "{\"name\":\"campaign_id\",\"operator\":\"optional_equal\",\"value\":null}," +
            "{\"name\":\"created_at\",\"operator\":\"within_last_day\",\"value\":30}]}]]}");
    }

    [Test]
    public void Serialize_ShouldOmitConditions_WhenNotSet()
    {
        // Arrange
        var request = new CreateContactSegmentRequest("Spring sale audience");

        // Act
        var json = JsonSerializer.Serialize(request, MailtrapJsonSerializerOptions.Default);

        // Assert
        json.Should().Be("{\"name\":\"Spring sale audience\"}");
    }
}
