using AutoHandel.Application.Abstractions;
using AutoHandel.Application.Brands;
using AwesomeAssertions;
using NSubstitute;

namespace AutoHandel.Application.Tests.Brands;

public sealed class GetBrandListHandlerTests
{
    [Fact]
    public async Task HandleAsync_PortReturnsBrands_ReturnsSameBrands()
    {
        // Arrange: a fake port instead of the database (NSubstitute), so the test runs in milliseconds.
        BrandListItem[] brands = [new(1, "Audi", "Niemcy", 3), new(2, "Toyota", "Japonia", 0)];
        var port = Substitute.For<IBrandListQuery>();
        port.GetAsync(Arg.Any<CancellationToken>()).Returns(brands);
        var handler = new GetBrandListHandler(port);

        // Act
        var result = await handler.HandleAsync(new GetBrandListQuery(), CancellationToken.None);

        // Assert
        result.Should().Equal(brands);
    }
}
