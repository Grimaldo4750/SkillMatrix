using Shouldly;
using SkillMatrix.Application.Features.Plants;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.Plants;

/// <summary>
/// Covers the structural rules a plant command must satisfy: a legal-entity-shaped RFC and a
/// time zone the runtime actually recognizes.
/// </summary>
public sealed class PlantValidationTests
{
    private const string ValidLegalEntityRfc = "ABC010101AB1";
    private const string ValidNaturalPersonRfc = "XAXX010101000";

    [Fact]
    public void CreatePlantValidation_accepts_a_well_formed_command()
    {
        var result = new CreatePlantValidation().Validate(ValidCommand());

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void CreatePlantValidation_rejects_a_natural_person_shaped_rfc()
    {
        var command = ValidCommand() with { Rfc = ValidNaturalPersonRfc };

        var result = new CreatePlantValidation().Validate(command);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreatePlantCommand.Rfc)
            && failure.ErrorMessage == "validation.plant.rfc.invalidStructure");
    }

    [Fact]
    public void CreatePlantValidation_rejects_an_unrecognized_time_zone()
    {
        var command = ValidCommand() with { TimeZoneId = "Not/ARealZone" };

        var result = new CreatePlantValidation().Validate(command);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreatePlantCommand.TimeZoneId)
            && failure.ErrorMessage == "validation.plant.timeZoneId.unknown");
    }

    [Fact]
    public void CreatePlantValidation_accepts_a_known_iana_time_zone()
    {
        var command = ValidCommand() with { TimeZoneId = "America/Mexico_City" };

        var result = new CreatePlantValidation().Validate(command);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void CreatePlantValidation_rejects_a_missing_code()
    {
        var command = ValidCommand() with { Code = string.Empty };

        var result = new CreatePlantValidation().Validate(command);

        result.IsValid.ShouldBeFalse();
    }

    private static CreatePlantCommand ValidCommand() => new(
        Code: "PLT-001",
        Name: "Juárez Plant 1",
        LegalName: "Componentes del Norte S.A. de C.V.",
        Rfc: ValidLegalEntityRfc,
        Address: "Av. Tecnológico 1200, Ciudad Juárez, Chihuahua",
        TimeZoneId: "America/Mexico_City");
}
