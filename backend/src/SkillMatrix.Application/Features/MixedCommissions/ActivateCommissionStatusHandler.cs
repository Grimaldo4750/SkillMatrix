using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Enums;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>
/// Transitions a mixed commission from <c>Draft</c> to <c>Active</c>, enforcing the
/// representation-parity and officer rules, and that no other commission at the same plant is
/// already active.
/// </summary>
public sealed class ActivateCommissionStatusHandler : ICommandHandler<ActivateCommissionStatusCommand, MixedCommissionResult>
{
    private readonly IMixedCommissionRepository mixedCommissions;
    private readonly IMixedCommissionMemberRepository members;

    /// <summary>Creates the handler over the mixed commission and member repositories.</summary>
    /// <param name="mixedCommissions">Data access for mixed commissions.</param>
    /// <param name="members">Data access for members of a mixed commission.</param>
    public ActivateCommissionStatusHandler(IMixedCommissionRepository mixedCommissions, IMixedCommissionMemberRepository members)
    {
        this.mixedCommissions = mixedCommissions;
        this.members = members;
    }

    /// <inheritdoc />
    public async ValueTask<MixedCommissionResult> Handle(
        ActivateCommissionStatusCommand command,
        CancellationToken cancellationToken)
    {
        var mixedCommission = await mixedCommissions.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(MixedCommission), command.Id);

        if (mixedCommission.Status != MixedCommissionStatus.Draft)
        {
            throw new ConflictException("error.mixedCommission.notDraft");
        }

        if (await mixedCommissions.HasCommissionInStatusAsync(
            mixedCommission.PlantId, MixedCommissionStatus.Active, mixedCommission.Id, cancellationToken))
        {
            throw new BusinessRuleViolationException("error.mixedCommission.anotherCommissionAlreadyActive");
        }

        var activeMembers = await members.GetActiveMembersAsync(mixedCommission.Id, cancellationToken);

        var employerCount = activeMembers.Count(member => member.RepresentedSide == RepresentedSide.Employer);
        var workerCount = activeMembers.Count(member => member.RepresentedSide == RepresentedSide.Worker);

        if (employerCount != workerCount)
        {
            throw new BusinessRuleViolationException("error.mixedCommission.representationNotBalanced");
        }

        var presidentCount = activeMembers.Count(member => member.Position == CommissionPosition.President);
        var secretaryCount = activeMembers.Count(member => member.Position == CommissionPosition.Secretary);

        if (presidentCount != 1 || secretaryCount != 1)
        {
            throw new BusinessRuleViolationException("error.mixedCommission.presidentAndSecretaryRequired");
        }

        mixedCommissions.SetExpectedVersion(mixedCommission, command.RowVersion);
        mixedCommission.Status = MixedCommissionStatus.Active;
        mixedCommissions.Update(mixedCommission);

        return mixedCommission.Adapt<MixedCommissionResult>();
    }
}
