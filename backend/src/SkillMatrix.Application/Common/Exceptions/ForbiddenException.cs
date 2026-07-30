namespace SkillMatrix.Application.Common.Exceptions;

/// <summary>
/// Raised when a known caller lacks the authority for an operation, including an attempt to
/// write a field that an official instrument fixes.
/// </summary>
public sealed class ForbiddenException : Exception
{
    /// <summary>Creates the exception for a refused caller.</summary>
    /// <param name="translationKey">Key identifying why the operation was refused.</param>
    public ForbiddenException(string translationKey)
        : base(translationKey) => TranslationKey = translationKey;

    /// <summary>Key identifying why the operation was refused.</summary>
    public string TranslationKey { get; }
}
