using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>
/// Replaces the writable fields of a mixed commission. The status and the legally-required flag
/// are never touched here: the first changes only through <c>activate-commission</c>, and the
/// second is judged once, at constitution.
/// </summary>
public sealed class UpdateMixedCommissionHandler : ICommandHandler<UpdateMixedCommissionCommand, MixedCommissionResult>
{
    private readonly IMixedCommissionRepository mixedCommissions;

    /// <summary>Creates the handler over the mixed commission repository.</summary>
    /// <param name="mixedCommissions">Data access for mixed commissions.</param>
    public UpdateMixedCommissionHandler(IMixedCommissionRepository mixedCommissions) => this.mixedCommissions = mixedCommissions;

    /// <inheritdoc />
    public async ValueTask<MixedCommissionResult> Handle(
        UpdateMixedCommissionCommand command,
        CancellationToken cancellationToken)
    {
        var mixedCommission = await mixedCommissions.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(MixedCommission), command.Id);

        mixedCommissions.SetExpectedVersion(mixedCommission, command.RowVersion);

        mixedCommission.PlantId = command.PlantId;
        mixedCommission.EstablishedOn = command.EstablishedOn;
        mixedCommission.RegistrationIdentifier = command.RegistrationIdentifier;
        mixedCommission.ValidFrom = command.ValidFrom;
        mixedCommission.ValidTo = command.ValidTo;

        mixedCommissions.Update(mixedCommission);

        return mixedCommission.Adapt<MixedCommissionResult>();
    }
}
