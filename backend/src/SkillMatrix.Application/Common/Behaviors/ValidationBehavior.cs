using FluentValidation;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Common.Behaviors;

/// <summary>
/// Runs every validator registered for a message before its handler sees it, and converts the
/// failures into the field-level collection the envelope carries. Validation runs here so that
/// no handler repeats it.
/// </summary>
/// <typeparam name="TMessage">The message being validated.</typeparam>
/// <typeparam name="TResponse">The response the handler produces.</typeparam>
public sealed class ValidationBehavior<TMessage, TResponse> : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    private readonly IEnumerable<IValidator<TMessage>> validators;

    /// <summary>Creates the behavior over the validators registered for the message.</summary>
    /// <param name="validators">Validators that apply to the message.</param>
    public ValidationBehavior(IEnumerable<IValidator<TMessage>> validators) =>
        this.validators = validators;

    /// <summary>Validates the message and passes it on, or refuses it with its failures.</summary>
    /// <param name="message">The message being handled.</param>
    /// <param name="next">The rest of the pipeline.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The response produced by the rest of the pipeline.</returns>
    /// <exception cref="ValidationFailedException">One or more fields failed validation.</exception>
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return await next(message, cancellationToken);
        }

        var errors = new List<FieldError>();

        foreach (var validator in validators)
        {
            // A fresh context per validator: ValidationContext<T> accumulates failures on a
            // mutable list as rules run, so sharing one context across validators would leak
            // an earlier validator's failures into every later validator's own result.
            var context = new ValidationContext<TMessage>(message);
            var result = await validator.ValidateAsync(context, cancellationToken);

            errors.AddRange(result.Errors.Select(failure =>
                new FieldError(ToCamelCase(failure.PropertyName), failure.ErrorMessage)));
        }

        if (errors.Count > 0)
        {
            throw new ValidationFailedException(errors);
        }

        return await next(message, cancellationToken);
    }

    private static string ToCamelCase(string propertyPath) =>
        string.Join('.', propertyPath.Split('.').Select(segment =>
            segment.Length == 0 ? segment : char.ToLowerInvariant(segment[0]) + segment[1..]));
}
