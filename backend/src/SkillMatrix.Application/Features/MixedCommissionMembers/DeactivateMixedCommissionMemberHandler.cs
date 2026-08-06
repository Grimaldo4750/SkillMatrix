using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Deactivates a mixed commission member, rejecting the request when it is already inactive.</summary>
public sealed class DeactivateMixedCommissionMemberHandler
    : ICommandHandler<DeactivateMixedCommissionMemberCommand, MixedCommissionMemberResult>
{
    private readonly IMixedCommissionMemberRepository members;

    /// <summary>Creates the handler over the mixed commission member repository.</summary>
    /// <param name="members">Data access for members of a mixed commission.</param>
    public DeactivateMixedCommissionMemberHandler(IMixedCommissionMemberRepository members) => this.members = members;

    /// <inheritdoc />
    public async ValueTask<MixedCommissionMemberResult> Handle(
        DeactivateMixedCommissionMemberCommand command,
        CancellationToken cancellationToken)
    {
        var member = await members.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(MixedCommissionMember), command.Id);

        if (!member.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        members.SetExpectedVersion(member, command.RowVersion);
        member.Deactivate();
        members.Update(member);

        return member.Adapt<MixedCommissionMemberResult>();
    }
}
