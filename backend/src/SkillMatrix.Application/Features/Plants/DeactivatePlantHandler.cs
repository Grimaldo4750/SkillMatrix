using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>
/// Deactivates a work centre, rejecting the request when it is already inactive or when active
/// areas or shifts still reference it.
/// </summary>
public sealed class DeactivatePlantHandler : ICommandHandler<DeactivatePlantCommand, PlantResult>
{
    private readonly IPlantRepository plants;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the plant repository and the dependency guard.</summary>
    /// <param name="plants">Data access for work centres.</param>
    /// <param name="dependencyGuard">Resolves what actively references the plant.</param>
    public DeactivatePlantHandler(IPlantRepository plants, IDependencyGuard dependencyGuard)
    {
        this.plants = plants;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<PlantResult> Handle(DeactivatePlantCommand command, CancellationToken cancellationToken)
    {
        var plant = await plants.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Plant), command.Id);

        if (!plant.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<Plant>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        plants.SetExpectedVersion(plant, command.RowVersion);
        plant.Deactivate();
        plants.Update(plant);

        return plant.Adapt<PlantResult>();
    }
}
