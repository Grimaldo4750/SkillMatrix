using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Common.Exceptions;

/// <summary>
/// Raised when a well-formed request is refused by a business rule. Where the rule is a
/// blocking reference, the references travel with the exception so the caller learns exactly
/// what stands in the way.
/// </summary>
public sealed class BusinessRuleViolationException : Exception
{
    /// <summary>Creates the exception for a refused rule.</summary>
    /// <param name="translationKey">Key identifying the rule that refused the request.</param>
    /// <param name="blockingReferences">Records that stand in the way, where the rule names any.</param>
    public BusinessRuleViolationException(
        string translationKey,
        IReadOnlyList<BlockingReference>? blockingReferences = null)
        : base(translationKey)
    {
        TranslationKey = translationKey;
        BlockingReferences = blockingReferences;
    }

    /// <summary>Key identifying the rule that refused the request.</summary>
    public string TranslationKey { get; }

    /// <summary>Records that stand in the way, where the rule names any.</summary>
    public IReadOnlyList<BlockingReference>? BlockingReferences { get; }
}
