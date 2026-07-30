using System.Text.RegularExpressions;
using SkillMatrix.Domain.Exceptions;

namespace SkillMatrix.Domain.ValueObjects;

/// <summary>
/// The eleven-digit social security number assigned to a worker by the national social security
/// institute. Stored as digits only so that formatting never varies between records.
/// </summary>
public readonly partial record struct SocialSecurityNumber
{
    private SocialSecurityNumber(string value) => Value = value;

    /// <summary>The eleven digits, without separators.</summary>
    public string Value { get; }

    /// <summary>Number of digits the number always has.</summary>
    public const int Length = 11;

    /// <summary>Creates the number, rejecting any value that is not eleven digits.</summary>
    /// <param name="value">The candidate number, with separators and whitespace allowed.</param>
    /// <returns>The validated number.</returns>
    /// <exception cref="DomainRuleViolationException">The value is not eleven digits.</exception>
    public static SocialSecurityNumber Create(string value)
    {
        if (!TryCreate(value, out var number))
        {
            throw new DomainRuleViolationException("validation.employee.socialSecurityNumber.invalidStructure");
        }

        return number;
    }

    /// <summary>Attempts to create the number without raising an exception.</summary>
    /// <param name="value">The candidate number.</param>
    /// <param name="number">The validated number when the attempt succeeds.</param>
    /// <returns><see langword="true"/> when the value reduces to exactly eleven digits.</returns>
    public static bool TryCreate(string? value, out SocialSecurityNumber number)
    {
        number = default;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var candidate = Separators().Replace(value, string.Empty);

        if (candidate.Length != Length || !DigitsOnly().IsMatch(candidate))
        {
            return false;
        }

        number = new SocialSecurityNumber(candidate);
        return true;
    }

    /// <summary>Returns the digits.</summary>
    /// <returns>The eleven-digit number.</returns>
    public override string ToString() => Value;

    [GeneratedRegex(@"[\s\-]", RegexOptions.CultureInvariant)]
    private static partial Regex Separators();

    [GeneratedRegex(@"^\d+$", RegexOptions.CultureInvariant)]
    private static partial Regex DigitsOnly();
}
