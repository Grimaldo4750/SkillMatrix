using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Restores a deactivated area, rejecting the request when its plant is inactive.</summary>
public sealed class ActivateAreaHandler : ICommandHandler<ActivateAreaCommand, AreaResult>
{
    private readonly IAreaRepository areas;
    private readonly IPlantRepository plants;

    /// <summary>Creates the handler over the area and plant repositories.</summary>
    /// <param name="areas">Data access for areas.</param>
    /// <param name="plants">Data access for work centres, used to check the parent's state.</param>
    public ActivateAreaHandler(IAreaRepository areas, IPlantRepository plants)
    {
        this.areas = areas;
        this.plants = plants;
    }

    /// <inheritdoc />
    public async ValueTask<AreaResult> Handle(ActivateAreaCommand command, CancellationToken cancellationToken)
    {
        var area = await areas.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Area), command.Id);

        if (area.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        var plant = await plants.GetByIdAsync(area.PlantId, cancellationToken);

        if (plant is null || !plant.IsActive)
        {
            throw new BusinessRuleViolationException("error.catalog.parentIsInactive");
        }

        areas.SetExpectedVersion(area, command.RowVersion);
        area.Activate();
        areas.Update(area);

        return area.Adapt<AreaResult>();
    }
}
