using System.Text.RegularExpressions;
using SkillMatrix.Domain.Exceptions;

namespace SkillMatrix.Domain.ValueObjects;

/// <summary>
/// The federal taxpayer registry code. Thirteen characters identify a natural person and twelve
/// identify a legal entity; both appear on labour skill certificates, the first for the worker
/// and the second for the employer.
/// </summary>
public readonly partial record struct Rfc
{
    private Rfc(string value, bool isLegalEntity)
    {
        Value = value;
        IsLegalEntity = isLegalEntity;
    }

    /// <summary>The normalized, upper-case code.</summary>
    public string Value { get; }

    /// <summary>Indicates whether the code identifies a legal entity rather than a natural person.</summary>
    public bool IsLegalEntity { get; }

    /// <summary>Creates a natural-person code, rejecting any other shape.</summary>
    /// <param name="value">The candidate code.</param>
    /// <returns>The validated code.</returns>
    /// <exception cref="DomainRuleViolationException">The value is not a valid natural-person code.</exception>
    public static Rfc CreateForNaturalPerson(string value) =>
        TryCreate(value, out var rfc) && !rfc.IsLegalEntity
            ? rfc
            : throw new DomainRuleViolationException("validation.employee.rfc.invalidStructure");

    /// <summary>Creates a legal-entity code, rejecting any other shape.</summary>
    /// <param name="value">The candidate code.</param>
    /// <returns>The validated code.</returns>
    /// <exception cref="DomainRuleViolationException">The value is not a valid legal-entity code.</exception>
    public static Rfc CreateForLegalEntity(string value) =>
        TryCreate(value, out var rfc) && rfc.IsLegalEntity
            ? rfc
            : throw new DomainRuleViolationException("validation.plant.rfc.invalidStructure");

    /// <summary>Attempts to create a code of either shape without raising an exception.</summary>
    /// <param name="value">The candidate code.</param>
    /// <param name="rfc">The validated code when the attempt succeeds.</param>
    /// <returns><see langword="true"/> when the value matches either official structure.</returns>
    public static bool TryCreate(string? value, out Rfc rfc)
    {
        rfc = default;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var candidate = value.Trim().ToUpperInvariant();

        if (NaturalPersonStructure().IsMatch(candidate))
        {
            rfc = new Rfc(candidate, isLegalEntity: false);
            return true;
        }

        if (LegalEntityStructure().IsMatch(candidate))
        {
            rfc = new Rfc(candidate, isLegalEntity: true);
            return true;
        }

        return false;
    }

    /// <summary>Returns the normalized code.</summary>
    /// <returns>The taxpayer registry code.</returns>
    public override string ToString() => Value;

    [GeneratedRegex(
        @"^[A-ZÑ&]{4}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[A-Z\d]{2}[A\d]$",
        RegexOptions.CultureInvariant)]
    private static partial Regex NaturalPersonStructure();

    [GeneratedRegex(
        @"^[A-ZÑ&]{3}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[A-Z\d]{2}[A\d]$",
        RegexOptions.CultureInvariant)]
    private static partial Regex LegalEntityStructure();
}
