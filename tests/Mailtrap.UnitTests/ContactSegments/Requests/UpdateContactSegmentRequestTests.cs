namespace Mailtrap.UnitTests.ContactSegments.Requests;


[TestFixture]
internal sealed class UpdateContactSegmentRequestTests
{
    [Test]
    public void Validate_ShouldPass_WhenNothingIsSet()
    {
        new UpdateContactSegmentRequest().Validate().IsValid.Should().BeTrue();
    }

    [Test]
    public void Validate_ShouldFail_WhenProvidedNameLengthIsInvalid([Values(0, 256)] int length)
    {
        // Arrange
        var request = new UpdateContactSegmentRequest
        {
            Name = TestContext.CurrentContext.Random.GetString(length)
        };

        // Act
        var result = request.Validate();

        // Assert
        result.IsValid.Should().BeFalse();
    }

    [Test]
    public void Serialize_ShouldOmitConditions_WhenOnlyNameIsSet()
    {
        // Arrange - PATCH semantics: a property left null is not sent, so the conditions stay as they are.
        var request = new UpdateContactSegmentRequest
        {
            Name = "Acme customers"
        };

        // Act
        var json = JsonSerializer.Serialize(request, MailtrapJsonSerializerOptions.Default);

        // Assert
        json.Should().Be("{\"name\":\"Acme customers\"}");
    }

    [Test]
    public void Serialize_ShouldSendEmptyConditions_WhenConditionsAreEmpty()
    {
        // Arrange - an empty list removes all conditions, unlike an unset (null) one.
        var request = new UpdateContactSegmentRequest
        {
            Conditions = []
        };

        // Act
        var json = JsonSerializer.Serialize(request, MailtrapJsonSerializerOptions.Default);

        // Assert
        json.Should().Be("{\"conditions\":[]}");
    }

    [Test]
    public void Serialize_ShouldSendConditions_WhenConditionsAreSet()
    {
        // Arrange
        var request = new UpdateContactSegmentRequest
        {
            Conditions =
            [
                [new ContactSegmentCondition { Name = "list_ids", Operator = "equal", Value = new List<long> { 3229 } }]
            ]
        };

        // Act
        var json = JsonSerializer.Serialize(request, MailtrapJsonSerializerOptions.Default);

        // Assert
        json.Should().Be("{\"conditions\":[[{\"name\":\"list_ids\",\"operator\":\"equal\",\"value\":[3229]}]]}");
    }

    [Test]
    public void Serialize_ShouldProduceEmptyBody_WhenNothingIsSet()
    {
        // Act
        var json = JsonSerializer.Serialize(new UpdateContactSegmentRequest(), MailtrapJsonSerializerOptions.Default);

        // Assert
        json.Should().Be("{}");
    }
}
