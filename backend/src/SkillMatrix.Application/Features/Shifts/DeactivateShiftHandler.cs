using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>
/// Deactivates a shift, rejecting the request when it is already inactive or when active
/// assignments or coverage requirements still reference it.
/// </summary>
public sealed class DeactivateShiftHandler : ICommandHandler<DeactivateShiftCommand, ShiftResult>
{
    private readonly IShiftRepository shifts;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the shift repository and the dependency guard.</summary>
    /// <param name="shifts">Data access for shifts.</param>
    /// <param name="dependencyGuard">Resolves what actively references the shift.</param>
    public DeactivateShiftHandler(IShiftRepository shifts, IDependencyGuard dependencyGuard)
    {
        this.shifts = shifts;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<ShiftResult> Handle(DeactivateShiftCommand command, CancellationToken cancellationToken)
    {
        var shift = await shifts.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Shift), command.Id);

        if (!shift.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<Shift>(command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        shifts.SetExpectedVersion(shift, command.RowVersion);
        shift.Deactivate();
        shifts.Update(shift);

        return shift.Adapt<ShiftResult>();
    }
}
