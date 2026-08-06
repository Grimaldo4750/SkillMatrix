using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.Areas;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.Areas;

/// <summary>
/// Covers the two rules specific to an entity with a parent: activation is refused when the
/// parent plant is inactive, and a hard delete is refused when anything still references the
/// area.
/// </summary>
public sealed class AreaLifecycleTests
{
    private readonly IAreaRepository areas = Substitute.For<IAreaRepository>();
    private readonly IPlantRepository plants = Substitute.For<IPlantRepository>();
    private readonly IDependencyGuard dependencyGuard = Substitute.For<IDependencyGuard>();

    [Fact]
    public async Task Activate_rejects_when_the_parent_plant_is_inactive()
    {
        var plant = NewPlant();
        plant.Deactivate();
        var area = NewArea(plant.Id);
        area.Deactivate();

        areas.GetByIdAsync(area.Id, Arg.Any<CancellationToken>()).Returns(area);
        plants.GetByIdAsync(plant.Id, Arg.Any<CancellationToken>()).Returns(plant);

        var handler = new ActivateAreaHandler(areas, plants);
        var command = new ActivateAreaCommand(area.Id, "Reopening.", area.RowVersion);

        var exception = await Should.ThrowAsync<BusinessRuleViolationException>(
            async () => await handler.Handle(command, CancellationToken.None));

        exception.TranslationKey.ShouldBe("error.catalog.parentIsInactive");
    }

    [Fact]
    public async Task Activate_succeeds_when_the_parent_plant_is_active()
    {
        var plant = NewPlant();
        var area = NewArea(plant.Id);
        area.Deactivate();

        areas.GetByIdAsync(area.Id, Arg.Any<CancellationToken>()).Returns(area);
        plants.GetByIdAsync(plant.Id, Arg.Any<CancellationToken>()).Returns(plant);

        var handler = new ActivateAreaHandler(areas, plants);
        var command = new ActivateAreaCommand(area.Id, "Reopening.", area.RowVersion);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsActive.ShouldBeTrue();
    }

    [Fact]
    public async Task Delete_rejects_an_area_with_active_dependents()
    {
        var area = NewArea(Guid.CreateVersion7());
        areas.GetByIdAsync(area.Id, Arg.Any<CancellationToken>()).Returns(area);
        dependencyGuard.FindActiveReferencesAsync<Area>(area.Id, Arg.Any<CancellationToken>())
            .Returns([new BlockingReference("Department", 1)]);

        var handler = new DeleteAreaHandler(areas, dependencyGuard);
        var command = new DeleteAreaCommand(area.Id, area.RowVersion);

        await Should.ThrowAsync<BusinessRuleViolationException>(
            async () => await handler.Handle(command, CancellationToken.None));

        areas.DidNotReceive().Remove(Arg.Any<Area>());
    }

    [Fact]
    public async Task Delete_removes_an_area_with_no_dependents()
    {
        var area = NewArea(Guid.CreateVersion7());
        areas.GetByIdAsync(area.Id, Arg.Any<CancellationToken>()).Returns(area);
        dependencyGuard.FindActiveReferencesAsync<Area>(area.Id, Arg.Any<CancellationToken>())
            .Returns([]);

        var handler = new DeleteAreaHandler(areas, dependencyGuard);
        var command = new DeleteAreaCommand(area.Id, area.RowVersion);

        await handler.Handle(command, CancellationToken.None);

        areas.Received(1).Remove(area);
    }

    private static Plant NewPlant() => new()
    {
        Code = "PLT-001",
        Name = "Plant One",
        LegalName = "Legal Name S.A. de C.V.",
        Rfc = SkillMatrix.Domain.ValueObjects.Rfc.CreateForLegalEntity("ABC010101AB1"),
        Address = "Address",
        TimeZoneId = "America/Mexico_City",
    };

    private static Area NewArea(Guid plantId) => new()
    {
        PlantId = plantId,
        Code = "A-01",
        Name = "Stamping",
    };
}
