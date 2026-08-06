using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>
/// Replaces the writable fields of a mixed commission member, rejecting a membership period
/// that overlaps another one the same employee already holds.
/// </summary>
public sealed class UpdateMixedCommissionMemberHandler
    : ICommandHandler<UpdateMixedCommissionMemberCommand, MixedCommissionMemberResult>
{
    private readonly IMixedCommissionMemberRepository members;

    /// <summary>Creates the handler over the mixed commission member repository.</summary>
    /// <param name="members">Data access for members of a mixed commission.</param>
    public UpdateMixedCommissionMemberHandler(IMixedCommissionMemberRepository members) => this.members = members;

    /// <inheritdoc />
    public async ValueTask<MixedCommissionMemberResult> Handle(
        UpdateMixedCommissionMemberCommand command,
        CancellationToken cancellationToken)
    {
        var member = await members.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(MixedCommissionMember), command.Id);

        if (await members.HasOverlappingMembershipAsync(
            command.MixedCommissionId, command.EmployeeId, command.MemberFrom, command.MemberTo, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.mixedCommissionMember.employeeId.overlappingMembership");
        }

        members.SetExpectedVersion(member, command.RowVersion);

        member.MixedCommissionId = command.MixedCommissionId;
        member.EmployeeId = command.EmployeeId;
        member.RepresentedSide = RepresentedSides.Parse(command.RepresentedSide);
        member.Position = CommissionPositions.Parse(command.Position);
        member.MemberFrom = command.MemberFrom;
        member.MemberTo = command.MemberTo;

        members.Update(member);

        return member.Adapt<MixedCommissionMemberResult>();
    }
}
