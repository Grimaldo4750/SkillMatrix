using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.Plants;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;
using SkillMatrix.Domain.ValueObjects;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.Plants;

/// <summary>
/// Covers the state and dependency rules of deactivating and reactivating a plant: an
/// already-inactive or already-active record refuses the redundant operation, and active
/// dependents block a deactivation rather than being cascaded through.
/// </summary>
public sealed class DeactivateActivatePlantHandlerTests
{
    private readonly IPlantRepository plants = Substitute.For<IPlantRepository>();
    private readonly IDependencyGuard dependencyGuard = Substitute.For<IDependencyGuard>();

    [Fact]
    public async Task Deactivate_rejects_a_record_that_is_already_inactive()
    {
        var plant = NewPlant();
        plant.Deactivate();
        plants.GetByIdAsync(plant.Id, Arg.Any<CancellationToken>()).Returns(plant);

        var handler = new DeactivatePlantHandler(plants, dependencyGuard);
        var command = new DeactivatePlantCommand(plant.Id, "No longer operating.", plant.RowVersion);

        var exception = await Should.ThrowAsync<ConflictException>(
            async () => await handler.Handle(command, CancellationToken.None));

        exception.TranslationKey.ShouldBe("error.catalog.recordAlreadyInactive");
    }

    [Fact]
    public async Task Deactivate_rejects_a_plant_with_active_dependents()
    {
        var plant = NewPlant();
        plants.GetByIdAsync(plant.Id, Arg.Any<CancellationToken>()).Returns(plant);
        dependencyGuard.FindActiveReferencesAsync<Plant>(plant.Id, Arg.Any<CancellationToken>())
            .Returns([new BlockingReference("Area", 2)]);

        var handler = new DeactivatePlantHandler(plants, dependencyGuard);
        var command = new DeactivatePlantCommand(plant.Id, "Retiring the site.", plant.RowVersion);

        var exception = await Should.ThrowAsync<BusinessRuleViolationException>(
            async () => await handler.Handle(command, CancellationToken.None));

        exception.TranslationKey.ShouldBe("error.catalog.hasActiveDependents");
        exception.BlockingReferences.ShouldNotBeNull();
        exception.BlockingReferences!.ShouldContain(reference => reference.EntityType == "Area" && reference.Count == 2);
    }

    [Fact]
    public async Task Deactivate_succeeds_when_active_and_free_of_dependents()
    {
        var plant = NewPlant();
        plants.GetByIdAsync(plant.Id, Arg.Any<CancellationToken>()).Returns(plant);
        dependencyGuard.FindActiveReferencesAsync<Plant>(plant.Id, Arg.Any<CancellationToken>())
            .Returns([]);

        var handler = new DeactivatePlantHandler(plants, dependencyGuard);
        var command = new DeactivatePlantCommand(plant.Id, "Retiring the site.", plant.RowVersion);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsActive.ShouldBeFalse();
        plants.Received(1).SetExpectedVersion(plant, plant.RowVersion);
        plants.Received(1).Update(plant);
    }

    [Fact]
    public async Task Activate_rejects_a_record_that_is_already_active()
    {
        var plant = NewPlant();
        plants.GetByIdAsync(plant.Id, Arg.Any<CancellationToken>()).Returns(plant);

        var handler = new ActivatePlantHandler(plants);
        var command = new ActivatePlantCommand(plant.Id, "Reopening the site.", plant.RowVersion);

        var exception = await Should.ThrowAsync<ConflictException>(
            async () => await handler.Handle(command, CancellationToken.None));

        exception.TranslationKey.ShouldBe("error.catalog.recordAlreadyActive");
    }

    [Fact]
    public async Task Activate_succeeds_for_an_inactive_record()
    {
        var plant = NewPlant();
        plant.Deactivate();
        plants.GetByIdAsync(plant.Id, Arg.Any<CancellationToken>()).Returns(plant);

        var handler = new ActivatePlantHandler(plants);
        var command = new ActivatePlantCommand(plant.Id, "Reopening the site.", plant.RowVersion);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsActive.ShouldBeTrue();
    }

    private static Plant NewPlant() => new()
    {
        Code = "PLT-001",
        Name = "Juárez Plant 1",
        LegalName = "Componentes del Norte S.A. de C.V.",
        Rfc = Rfc.CreateForLegalEntity("ABC010101AB1"),
        Address = "Av. Tecnológico 1200, Ciudad Juárez, Chihuahua",
        TimeZoneId = "America/Mexico_City",
    };
}
