using FluentValidation;
using Mediator;
using Shouldly;
using SkillMatrix.Application.Common.Behaviors;
using SkillMatrix.Application.Common.Exceptions;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Behaviors;

/// <summary>
/// Covers the pipeline behavior that turns FluentValidation failures into the envelope's
/// field-level error collection before a handler ever runs.
/// </summary>
public sealed class ValidationBehaviorTests
{
    [Fact]
    public async Task Handle_passes_through_when_no_validators_are_registered()
    {
        var behavior = new ValidationBehavior<TestMessage, string>([]);

        var response = await behavior.Handle(ValidMessage(), Next("ok"), CancellationToken.None);

        response.ShouldBe("ok");
    }

    [Fact]
    public async Task Handle_passes_through_when_validation_finds_no_failures()
    {
        var behavior = new ValidationBehavior<TestMessage, string>([new TestMessageValidator()]);

        var response = await behavior.Handle(ValidMessage(), Next("ok"), CancellationToken.None);

        response.ShouldBe("ok");
    }

    [Fact]
    public async Task Handle_throws_with_the_camelCase_field_and_the_error_message_on_failure()
    {
        var behavior = new ValidationBehavior<TestMessage, string>([new TestMessageValidator()]);
        var message = new TestMessage(string.Empty, new TestAddress(string.Empty));

        var exception = await Should.ThrowAsync<ValidationFailedException>(
            async () => await behavior.Handle(message, Next("ok"), CancellationToken.None));

        exception.Errors.ShouldContain(error =>
            error.Field == "name" && error.Message == "Name is required.");
    }

    [Fact]
    public async Task Handle_converts_a_nested_property_path_to_camelCase()
    {
        var behavior = new ValidationBehavior<TestMessage, string>([new TestMessageValidator()]);
        var message = new TestMessage("Plant One", new TestAddress(string.Empty));

        var exception = await Should.ThrowAsync<ValidationFailedException>(
            async () => await behavior.Handle(message, Next("ok"), CancellationToken.None));

        exception.Errors.ShouldContain(error =>
            error.Field == "address.street" && error.Message == "Street is required.");
    }

    [Fact]
    public async Task Handle_aggregates_failures_from_every_registered_validator()
    {
        var behavior = new ValidationBehavior<TestMessage, string>(
            [new TestMessageValidator(), new SecondTestMessageValidator()]);
        var message = new TestMessage(string.Empty, new TestAddress("Main St"));

        var exception = await Should.ThrowAsync<ValidationFailedException>(
            async () => await behavior.Handle(message, Next("ok"), CancellationToken.None));

        exception.Errors.Count.ShouldBe(2);
    }

    private static TestMessage ValidMessage() => new("Plant One", new TestAddress("Main St"));

    private static MessageHandlerDelegate<TestMessage, string> Next(string response) =>
        (message, cancellationToken) => ValueTask.FromResult(response);

    private sealed record TestAddress(string Street);

    private sealed record TestMessage(string Name, TestAddress Address) : IQuery<string>;

    private sealed class TestMessageValidator : AbstractValidator<TestMessage>
    {
        public TestMessageValidator()
        {
            RuleFor(message => message.Name).NotEmpty().WithMessage("Name is required.");
            RuleFor(message => message.Address.Street).NotEmpty().WithMessage("Street is required.");
        }
    }

    private sealed class SecondTestMessageValidator : AbstractValidator<TestMessage>
    {
        public SecondTestMessageValidator()
        {
            RuleFor(message => message.Name).MinimumLength(3).WithMessage("Name is too short.");
        }
    }
}
