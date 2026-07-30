using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Common.Exceptions;

/// <summary>
/// Raised when supplied fields fail validation. It carries the field-level failures so the
/// middleware can place them in the envelope unchanged.
/// </summary>
public sealed class ValidationFailedException : Exception
{
    /// <summary>Creates the exception from the failures that were found.</summary>
    /// <param name="errors">The field-level failures.</param>
    public ValidationFailedException(IReadOnlyList<FieldError> errors)
        : base("response.validationFailed") => Errors = errors;

    /// <summary>The field-level failures.</summary>
    public IReadOnlyList<FieldError> Errors { get; }
}
