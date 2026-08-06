using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>
/// Restores a deactivated work centre. A plant has no parent, so there is no parent-inactive
/// rule to check — unlike every other organization catalog.
/// </summary>
public sealed class ActivatePlantHandler : ICommandHandler<ActivatePlantCommand, PlantResult>
{
    private readonly IPlantRepository plants;

    /// <summary>Creates the handler over the plant repository.</summary>
    /// <param name="plants">Data access for work centres.</param>
    public ActivatePlantHandler(IPlantRepository plants) => this.plants = plants;

    /// <inheritdoc />
    public async ValueTask<PlantResult> Handle(ActivatePlantCommand command, CancellationToken cancellationToken)
    {
        var plant = await plants.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Plant), command.Id);

        if (plant.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        plants.SetExpectedVersion(plant, command.RowVersion);
        plant.Activate();
        plants.Update(plant);

        return plant.Adapt<PlantResult>();
    }
}
