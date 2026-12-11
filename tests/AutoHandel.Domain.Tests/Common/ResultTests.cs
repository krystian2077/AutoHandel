using AutoHandel.Domain.Common;
using AwesomeAssertions;

namespace AutoHandel.Domain.Tests.Common;

public sealed class ResultTests
{
    private static readonly Error _someError = new("Vehicle.NotFound", "Vehicle not found.");

    [Fact]
    public void Success_Always_HasNoErrors()
    {
        var result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Failure_WithError_ContainsThatError()
    {
        var result = Result.Failure(_someError);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle().Which.Should().Be(_someError);
    }

    [Fact]
    public void Failure_WithEmptyErrorList_Throws()
    {
        var act = () => Result.Failure([]);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ImplicitConversion_FromError_ReturnsFailure()
    {
        Result result = _someError;

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle().Which.Should().Be(_someError);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(-7)]
    public void GenericSuccess_WithValue_ReturnsThatValue(int value)
    {
        var result = Result<int>.Success(value);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(value);
    }

    [Fact]
    public void GenericFailure_ReadingValue_Throws()
    {
        var result = Result<int>.Failure(_someError);

        var act = () => result.Value;

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void GenericImplicitConversion_FromValue_ReturnsSuccess()
    {
        Result<string> result = "ZK/2026/0001";

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("ZK/2026/0001");
    }

    [Fact]
    public void GenericImplicitConversion_FromError_ReturnsFailure()
    {
        Result<int> result = _someError;

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle().Which.Should().Be(_someError);
    }

    [Fact]
    public void GenericFailure_WithErrorList_KeepsAllErrors()
    {
        Error[] errors = [_someError, new("Price.NotPositive", "Price must be positive.", "Price")];

        var result = Result<int>.Failure(errors);

        result.Errors.Should().Equal(errors);
    }
}
