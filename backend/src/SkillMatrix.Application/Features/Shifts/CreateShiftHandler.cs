using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>
/// Creates a shift, rejecting a code already in use within the plant. Whether the shift crosses
/// midnight is derived from its times, never accepted from the caller.
/// </summary>
public sealed class CreateShiftHandler : ICommandHandler<CreateShiftCommand, ShiftResult>
{
    private readonly IShiftRepository shifts;

    /// <summary>Creates the handler over the shift repository.</summary>
    /// <param name="shifts">Data access for shifts.</param>
    public CreateShiftHandler(IShiftRepository shifts) => this.shifts = shifts;

    /// <inheritdoc />
    public async ValueTask<ShiftResult> Handle(CreateShiftCommand command, CancellationToken cancellationToken)
    {
        if (await shifts.CodeExistsAsync(command.Code, command.PlantId, null, cancellationToken))
        {
            throw new ConflictException("validation.shift.code.notUnique");
        }

        var shift = new Shift
        {
            PlantId = command.PlantId,
            Code = command.Code,
            Name = command.Name,
            StartTime = command.StartTime,
            EndTime = command.EndTime,
        };
        shift.RefreshMidnightCrossing();

        shifts.Add(shift);

        return shift.Adapt<ShiftResult>();
    }
}
