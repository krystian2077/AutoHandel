using AutoHandel.Application.Common.Decorators;
using AutoHandel.Application.Common.Messaging;
using AutoHandel.Domain.Common;
using AwesomeAssertions;
using FluentValidation;
using NSubstitute;

namespace AutoHandel.Application.Tests.Common.Decorators;

public sealed class ValidationDecoratorTests
{
    private readonly ICommandHandler<TestCommand, Result<int>> _handler =
        Substitute.For<ICommandHandler<TestCommand, Result<int>>>();

    [Fact]
    public async Task HandleAsync_InvalidCommand_ReturnsFailureWithoutCallingHandler()
    {
        var decorator = CreateDecorator(PriceValidator());

        var result = await decorator.HandleAsync(new TestCommand("Audi A4", Price: 0), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle().Which.PropertyName.Should().Be(nameof(TestCommand.Price));
        await _handler.DidNotReceiveWithAnyArgs().HandleAsync(default!, default);
    }

    [Fact]
    public async Task HandleAsync_ValidCommand_ReturnsHandlerResult()
    {
        var command = new TestCommand("Audi A4", Price: 45_000m);
        _handler.HandleAsync(command, Arg.Any<CancellationToken>()).Returns(Result<int>.Success(7));
        var decorator = CreateDecorator(PriceValidator());

        var result = await decorator.HandleAsync(command, CancellationToken.None);

        result.Value.Should().Be(7);
        await _handler.Received(1).HandleAsync(command, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_NoValidators_CallsHandler()
    {
        var command = new TestCommand("Audi A4", Price: 0);
        _handler.HandleAsync(command, Arg.Any<CancellationToken>()).Returns(Result<int>.Success(1));
        var decorator = CreateDecorator();

        var result = await decorator.HandleAsync(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_TwoValidatorsBothFailing_ReturnsErrorFromEach()
    {
        var nameValidator = new InlineValidator<TestCommand>();
        nameValidator.RuleFor(c => c.Name).NotEmpty();
        var decorator = CreateDecorator(PriceValidator(), nameValidator);

        var result = await decorator.HandleAsync(new TestCommand("", Price: -1), CancellationToken.None);

        result.Errors.Select(e => e.PropertyName)
            .Should().BeEquivalentTo([nameof(TestCommand.Price), nameof(TestCommand.Name)]);
    }

    private ValidationDecorator<TestCommand, Result<int>> CreateDecorator(params IValidator<TestCommand>[] validators) =>
        new(_handler, validators);

    private static InlineValidator<TestCommand> PriceValidator()
    {
        var validator = new InlineValidator<TestCommand>();
        validator.RuleFor(c => c.Price).GreaterThan(0);
        return validator;
    }
}

public sealed record TestCommand(string Name, decimal Price);
