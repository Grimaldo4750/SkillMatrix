namespace SkillMatrix.Domain.Exceptions;

/// <summary>
/// Raised when an operation would breach an invariant the domain guarantees. The message is a
/// translation key so that no user-facing wording originates in the backend.
/// </summary>
public sealed class DomainRuleViolationException : Exception
{
    /// <summary>Creates the exception for a violated rule.</summary>
    /// <param name="translationKey">The key the presentation layer resolves into a message.</param>
    public DomainRuleViolationException(string translationKey)
        : base(translationKey) => TranslationKey = translationKey;

    /// <summary>The key identifying the violated rule.</summary>
    public string TranslationKey { get; }
}
