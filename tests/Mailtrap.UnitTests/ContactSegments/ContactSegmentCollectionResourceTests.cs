namespace Mailtrap.UnitTests.ContactSegments;


[TestFixture]
internal sealed class ContactSegmentCollectionResourceTests
{
    private readonly IRestResourceCommandFactory _commandFactoryMock = Mock.Of<IRestResourceCommandFactory>();
    private readonly Uri _resourceUri = EndpointsTestConstants.ApiDefaultUrl
        .Append(
            UrlSegmentsTestConstants.ApiRootSegment,
            UrlSegmentsTestConstants.AccountsSegment)
        .Append(TestContext.CurrentContext.Random.NextLong())
        .Append(UrlSegmentsTestConstants.ContactsSegment)
        .Append(UrlSegmentsTestConstants.SegmentsSegment);


    #region Constructor

    [Test]
    public void Constructor_ShouldThrowArgumentNullException_WhenCommandFactoryIsNull()
    {
        // Act
        var act = () => new ContactSegmentCollectionResource(null!, _resourceUri);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Constructor_ShouldThrowArgumentNullException_WhenUriIsNull()
    {
        // Act
        var act = () => new ContactSegmentCollectionResource(_commandFactoryMock, null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void ResourceUri_ShouldBeInitializedProperly()
    {
        // Arrange
        var client = CreateResource();

        // Assert
        client.ResourceUri.Should().Be(_resourceUri);
    }

    #endregion


    #region GetAll

    [Test]
    public async Task GetAll_ShouldNotAppendQueryParameters_WhenCalledWithoutFilter()
    {
        // Arrange
        var commandFactoryMock = new Mock<IRestResourceCommandFactory>();
        var commandMock = new Mock<IRestResourceCommand<ContactSegmentList>>();
        commandMock
            .Setup(c => c.Execute(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ContactSegmentList());
        commandFactoryMock
            .Setup(f => f.CreateGet<ContactSegmentList>(It.IsAny<Uri>()))
            .Returns(commandMock.Object);

        var resource = new ContactSegmentCollectionResource(commandFactoryMock.Object, _resourceUri);

        // Act
        await resource.GetAll();

        // Assert
        commandFactoryMock.Verify(f => f.CreateGet<ContactSegmentList>(_resourceUri), Times.Once);
    }

    [Test]
    public async Task GetAll_ShouldAppendTokenAndPerPageQueryParameters_WhenProvided()
    {
        // Arrange
        var commandFactoryMock = new Mock<IRestResourceCommandFactory>();
        var commandMock = new Mock<IRestResourceCommand<ContactSegmentList>>();
        commandMock
            .Setup(c => c.Execute(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ContactSegmentList());

        Uri? capturedUri = null;
        commandFactoryMock
            .Setup(f => f.CreateGet<ContactSegmentList>(It.IsAny<Uri>()))
            .Callback<Uri, string[]>((uri, _) => capturedUri = uri)
            .Returns(commandMock.Object);

        var resource = new ContactSegmentCollectionResource(commandFactoryMock.Object, _resourceUri);
        var filter = new ContactSegmentListFilter { Token = 2, PerPage = 20 };

        // Act
        await resource.GetAll(filter);

        // Assert
        capturedUri.Should().NotBeNull();
        capturedUri!.Query.Should().Be("?token=2&per_page=20");
    }

    #endregion


    private ContactSegmentCollectionResource CreateResource() => new(_commandFactoryMock, _resourceUri);
}
