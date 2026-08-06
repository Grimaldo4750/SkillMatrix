using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>
/// Restores a deactivated mixed commission. A commission has no parent, so there is no
/// parent-inactive rule to check.
/// </summary>
public sealed class ActivateMixedCommissionHandler : ICommandHandler<ActivateMixedCommissionCommand, MixedCommissionResult>
{
    private readonly IMixedCommissionRepository mixedCommissions;

    /// <summary>Creates the handler over the mixed commission repository.</summary>
    /// <param name="mixedCommissions">Data access for mixed commissions.</param>
    public ActivateMixedCommissionHandler(IMixedCommissionRepository mixedCommissions) => this.mixedCommissions = mixedCommissions;

    /// <inheritdoc />
    public async ValueTask<MixedCommissionResult> Handle(
        ActivateMixedCommissionCommand command,
        CancellationToken cancellationToken)
    {
        var mixedCommission = await mixedCommissions.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(MixedCommission), command.Id);

        if (mixedCommission.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        mixedCommissions.SetExpectedVersion(mixedCommission, command.RowVersion);
        mixedCommission.Activate();
        mixedCommissions.Update(mixedCommission);

        return mixedCommission.Adapt<MixedCommissionResult>();
    }
}
