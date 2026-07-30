using System.Text.RegularExpressions;
using SkillMatrix.Domain.Exceptions;

namespace SkillMatrix.Domain.ValueObjects;

/// <summary>
/// The eighteen-character personal population registry code that identifies a worker on the
/// labour skill certificate. Structural validity is enforced here so that no code path can
/// persist a value that would invalidate the legal document.
/// </summary>
public readonly partial record struct Curp
{
    private Curp(string value) => Value = value;

    /// <summary>The normalized, upper-case code.</summary>
    public string Value { get; }

    /// <summary>Number of characters an official code always has.</summary>
    public const int Length = 18;

    /// <summary>Creates the code, rejecting any value that does not match the official structure.</summary>
    /// <param name="value">The candidate code, in any casing and with surrounding whitespace allowed.</param>
    /// <returns>The validated code.</returns>
    /// <exception cref="DomainRuleViolationException">The value does not match the official structure.</exception>
    public static Curp Create(string value)
    {
        if (!TryCreate(value, out var curp))
        {
            throw new DomainRuleViolationException("validation.employee.curp.invalidStructure");
        }

        return curp;
    }

    /// <summary>Attempts to create the code without raising an exception.</summary>
    /// <param name="value">The candidate code.</param>
    /// <param name="curp">The validated code when the attempt succeeds.</param>
    /// <returns><see langword="true"/> when the value matches the official structure.</returns>
    public static bool TryCreate(string? value, out Curp curp)
    {
        curp = default;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var candidate = value.Trim().ToUpperInvariant();

        if (!OfficialStructure().IsMatch(candidate))
        {
            return false;
        }

        curp = new Curp(candidate);
        return true;
    }

    /// <summary>Returns the normalized code.</summary>
    /// <returns>The eighteen-character code.</returns>
    public override string ToString() => Value;

    [GeneratedRegex(
        @"^[A-Z][AEIOUX][A-Z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HM](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS|NE)[B-DF-HJ-NP-TV-Z]{3}[A-Z\d]\d$",
        RegexOptions.CultureInvariant)]
    private static partial Regex OfficialStructure();
}
