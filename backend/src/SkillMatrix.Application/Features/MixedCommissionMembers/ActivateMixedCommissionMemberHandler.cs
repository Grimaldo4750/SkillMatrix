using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Restores a deactivated mixed commission member, rejecting the request when its commission is inactive.</summary>
public sealed class ActivateMixedCommissionMemberHandler
    : ICommandHandler<ActivateMixedCommissionMemberCommand, MixedCommissionMemberResult>
{
    private readonly IMixedCommissionMemberRepository members;
    private readonly IMixedCommissionRepository mixedCommissions;

    /// <summary>Creates the handler over the member and commission repositories.</summary>
    /// <param name="members">Data access for members of a mixed commission.</param>
    /// <param name="mixedCommissions">Data access for mixed commissions, used to check the parent's state.</param>
    public ActivateMixedCommissionMemberHandler(
        IMixedCommissionMemberRepository members,
        IMixedCommissionRepository mixedCommissions)
    {
        this.members = members;
        this.mixedCommissions = mixedCommissions;
    }

    /// <inheritdoc />
    public async ValueTask<MixedCommissionMemberResult> Handle(
        ActivateMixedCommissionMemberCommand command,
        CancellationToken cancellationToken)
    {
        var member = await members.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(MixedCommissionMember), command.Id);

        if (member.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        var mixedCommission = await mixedCommissions.GetByIdAsync(member.MixedCommissionId, cancellationToken);

        if (mixedCommission is null || !mixedCommission.IsActive)
        {
            throw new BusinessRuleViolationException("error.catalog.parentIsInactive");
        }

        members.SetExpectedVersion(member, command.RowVersion);
        member.Activate();
        members.Update(member);

        return member.Adapt<MixedCommissionMemberResult>();
    }
}
