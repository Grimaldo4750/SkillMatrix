using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Restores a deactivated shift, rejecting the request when its plant is inactive.</summary>
public sealed class ActivateShiftHandler : ICommandHandler<ActivateShiftCommand, ShiftResult>
{
    private readonly IShiftRepository shifts;
    private readonly IPlantRepository plants;

    /// <summary>Creates the handler over the shift and plant repositories.</summary>
    /// <param name="shifts">Data access for shifts.</param>
    /// <param name="plants">Data access for work centres, used to check the parent's state.</param>
    public ActivateShiftHandler(IShiftRepository shifts, IPlantRepository plants)
    {
        this.shifts = shifts;
        this.plants = plants;
    }

    /// <inheritdoc />
    public async ValueTask<ShiftResult> Handle(ActivateShiftCommand command, CancellationToken cancellationToken)
    {
        var shift = await shifts.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Shift), command.Id);

        if (shift.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        var plant = await plants.GetByIdAsync(shift.PlantId, cancellationToken);

        if (plant is null || !plant.IsActive)
        {
            throw new BusinessRuleViolationException("error.catalog.parentIsInactive");
        }

        shifts.SetExpectedVersion(shift, command.RowVersion);
        shift.Activate();
        shifts.Update(shift);

        return shift.Adapt<ShiftResult>();
    }
}
