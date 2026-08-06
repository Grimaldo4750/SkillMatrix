using SkillMatrix.Domain.Exceptions;
using SkillMatrix.Domain.ValueObjects;
using Shouldly;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Domain;

/// <summary>
/// Covers structural validation of the Mexican identifiers that appear on the DC-3 constancia:
/// a malformed value here would produce an invalid legal document, so validation lives in the
/// domain and is tested at that boundary.
/// </summary>
public sealed class ValueObjectTests
{
    // A widely used generic placeholder issued to foreign nationals in Mexican systems —
    // structurally valid, not tied to a real person.
    private const string ValidCurp = "XAXX010101HNEXXXA4";

    // The matching generic placeholder RFC for the same case.
    private const string ValidNaturalPersonRfc = "XAXX010101000";

    private const string ValidLegalEntityRfc = "ABC010101AB1";

    [Theory]
    [InlineData(ValidCurp)]
    [InlineData("xaxx010101hnexxxa4")]
    public void Curp_Create_accepts_a_structurally_valid_code(string value)
    {
        var curp = Curp.Create(value);

        curp.Value.ShouldBe(value.Trim().ToUpperInvariant());
    }

    [Theory]
    [InlineData("")]
    [InlineData("TOOSHORT")]
    [InlineData("XAXX010101XNEXXXA4")] // 'X' is not a valid sex character (must be H or M)
    [InlineData("1AXX010101HNEXXXA4")] // must start with a letter
    public void Curp_Create_rejects_a_malformed_code(string value)
    {
        Should.Throw<DomainRuleViolationException>(() => Curp.Create(value))
            .TranslationKey.ShouldBe("validation.employee.curp.invalidStructure");
    }

    [Fact]
    public void Curp_TryCreate_returns_false_without_throwing_for_a_malformed_code()
    {
        var succeeded = Curp.TryCreate("invalid", out var curp);

        succeeded.ShouldBeFalse();
        curp.ShouldBe(default);
    }

    [Fact]
    public void Rfc_CreateForNaturalPerson_accepts_the_thirteen_character_structure()
    {
        var rfc = Rfc.CreateForNaturalPerson(ValidNaturalPersonRfc);

        rfc.Value.ShouldBe(ValidNaturalPersonRfc);
        rfc.IsLegalEntity.ShouldBeFalse();
    }

    [Fact]
    public void Rfc_CreateForNaturalPerson_rejects_a_legal_entity_shaped_code()
    {
        Should.Throw<DomainRuleViolationException>(() => Rfc.CreateForNaturalPerson(ValidLegalEntityRfc))
            .TranslationKey.ShouldBe("validation.employee.rfc.invalidStructure");
    }

    [Fact]
    public void Rfc_CreateForLegalEntity_accepts_the_twelve_character_structure()
    {
        var rfc = Rfc.CreateForLegalEntity(ValidLegalEntityRfc);

        rfc.Value.ShouldBe(ValidLegalEntityRfc);
        rfc.IsLegalEntity.ShouldBeTrue();
    }

    [Fact]
    public void Rfc_CreateForLegalEntity_rejects_a_natural_person_shaped_code()
    {
        Should.Throw<DomainRuleViolationException>(() => Rfc.CreateForLegalEntity(ValidNaturalPersonRfc))
            .TranslationKey.ShouldBe("validation.plant.rfc.invalidStructure");
    }

    [Theory]
    [InlineData("12345678901")]
    [InlineData("123-456-78901")]
    [InlineData(" 12345678901 ")]
    public void SocialSecurityNumber_Create_accepts_eleven_digits_with_separators_stripped(string value)
    {
        var number = SocialSecurityNumber.Create(value);

        number.Value.ShouldBe("12345678901");
    }

    [Theory]
    [InlineData("1234567890")] // ten digits
    [InlineData("123456789012")] // twelve digits
    [InlineData("1234567890A")] // non-digit
    public void SocialSecurityNumber_Create_rejects_a_value_that_is_not_eleven_digits(string value)
    {
        Should.Throw<DomainRuleViolationException>(() => SocialSecurityNumber.Create(value))
            .TranslationKey.ShouldBe("validation.employee.socialSecurityNumber.invalidStructure");
    }
}
