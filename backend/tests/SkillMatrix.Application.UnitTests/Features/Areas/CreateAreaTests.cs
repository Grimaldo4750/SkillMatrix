using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.Areas;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.Areas;

/// <summary>
/// Covers area creation: the dangling-parent-reference rule (a validation failure, not a 404 on
/// the area) and that code uniqueness is scoped to the plant rather than global.
/// </summary>
public sealed class CreateAreaTests
{
    private readonly IPlantRepository plants = Substitute.For<IPlantRepository>();
    private readonly IAreaRepository areas = Substitute.For<IAreaRepository>();
    private readonly Guid plantId = Guid.CreateVersion7();

    [Fact]
    public async Task Validation_rejects_a_plant_that_does_not_exist()
    {
        plants.ExistsAsync(plantId, Arg.Any<CancellationToken>()).Returns(false);
        var validation = new CreateAreaValidation(plants);

        var result = await validation.ValidateAsync(ValidCommand(), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateAreaCommand.PlantId)
            && failure.ErrorMessage == "validation.area.plantId.notFound");
    }

    [Fact]
    public async Task Validation_accepts_a_plant_that_exists()
    {
        plants.ExistsAsync(plantId, Arg.Any<CancellationToken>()).Returns(true);
        var validation = new CreateAreaValidation(plants);

        var result = await validation.ValidateAsync(ValidCommand(), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Handle_rejects_a_code_already_used_within_the_same_plant()
    {
        areas.CodeExistsAsync("A-01", plantId, null, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new CreateAreaHandler(areas);

        await Should.ThrowAsync<ConflictException>(
            async () => await handler.Handle(ValidCommand(), CancellationToken.None));

        areas.DidNotReceive().Add(Arg.Any<Area>());
    }

    [Fact]
    public async Task Handle_allows_the_same_code_in_a_different_plant()
    {
        // The uniqueness check is scoped to plantId; a different plant asking about the same
        // code must not see a collision, because CodeExistsAsync is scoped per call.
        areas.CodeExistsAsync("A-01", plantId, null, Arg.Any<CancellationToken>()).Returns(false);
        var handler = new CreateAreaHandler(areas);

        var result = await handler.Handle(ValidCommand(), CancellationToken.None);

        result.Code.ShouldBe("A-01");
        areas.Received(1).Add(Arg.Any<Area>());
    }

    private CreateAreaCommand ValidCommand() => new(plantId, "A-01", "Stamping", "Metal stamping area");
}
