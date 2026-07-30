namespace SkillMatrix.Application.Common.Exceptions;

/// <summary>
/// Raised when an operation clashes with the current state: a taken code, an already inactive
/// record, or a concurrency token that no longer matches.
/// </summary>
public sealed class ConflictException : Exception
{
    /// <summary>Creates the exception for a clash with the current state.</summary>
    /// <param name="translationKey">Key identifying which clash occurred.</param>
    public ConflictException(string translationKey)
        : base(translationKey) => TranslationKey = translationKey;

    /// <summary>Key identifying which clash occurred.</summary>
    public string TranslationKey { get; }
}
