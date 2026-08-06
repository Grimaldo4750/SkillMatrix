using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>
/// Deactivates a mixed commission, rejecting the request when it is already inactive or when
/// active members still reference it.
/// </summary>
public sealed class DeactivateMixedCommissionHandler : ICommandHandler<DeactivateMixedCommissionCommand, MixedCommissionResult>
{
    private readonly IMixedCommissionRepository mixedCommissions;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the mixed commission repository and the dependency guard.</summary>
    /// <param name="mixedCommissions">Data access for mixed commissions.</param>
    /// <param name="dependencyGuard">Resolves what actively references the commission.</param>
    public DeactivateMixedCommissionHandler(IMixedCommissionRepository mixedCommissions, IDependencyGuard dependencyGuard)
    {
        this.mixedCommissions = mixedCommissions;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<MixedCommissionResult> Handle(
        DeactivateMixedCommissionCommand command,
        CancellationToken cancellationToken)
    {
        var mixedCommission = await mixedCommissions.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(MixedCommission), command.Id);

        if (!mixedCommission.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<MixedCommission>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        mixedCommissions.SetExpectedVersion(mixedCommission, command.RowVersion);
        mixedCommission.Deactivate();
        mixedCommissions.Update(mixedCommission);

        return mixedCommission.Adapt<MixedCommissionResult>();
    }
}
