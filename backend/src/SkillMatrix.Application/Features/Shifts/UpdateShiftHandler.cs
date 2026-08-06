using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Replaces the writable fields of a shift, rejecting a code already in use.</summary>
public sealed class UpdateShiftHandler : ICommandHandler<UpdateShiftCommand, ShiftResult>
{
    private readonly IShiftRepository shifts;

    /// <summary>Creates the handler over the shift repository.</summary>
    /// <param name="shifts">Data access for shifts.</param>
    public UpdateShiftHandler(IShiftRepository shifts) => this.shifts = shifts;

    /// <inheritdoc />
    public async ValueTask<ShiftResult> Handle(UpdateShiftCommand command, CancellationToken cancellationToken)
    {
        var shift = await shifts.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Shift), command.Id);

        if (await shifts.CodeExistsAsync(command.Code, command.PlantId, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.shift.code.notUnique");
        }

        shifts.SetExpectedVersion(shift, command.RowVersion);

        shift.PlantId = command.PlantId;
        shift.Code = command.Code;
        shift.Name = command.Name;
        shift.StartTime = command.StartTime;
        shift.EndTime = command.EndTime;
        shift.RefreshMidnightCrossing();

        shifts.Update(shift);

        return shift.Adapt<ShiftResult>();
    }
}
