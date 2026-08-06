using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>
/// Adds a member to a mixed commission, rejecting a membership period that overlaps one the
/// same employee already holds on the same commission.
/// </summary>
public sealed class CreateMixedCommissionMemberHandler
    : ICommandHandler<CreateMixedCommissionMemberCommand, MixedCommissionMemberResult>
{
    private readonly IMixedCommissionMemberRepository members;

    /// <summary>Creates the handler over the mixed commission member repository.</summary>
    /// <param name="members">Data access for members of a mixed commission.</param>
    public CreateMixedCommissionMemberHandler(IMixedCommissionMemberRepository members) => this.members = members;

    /// <inheritdoc />
    public async ValueTask<MixedCommissionMemberResult> Handle(
        CreateMixedCommissionMemberCommand command,
        CancellationToken cancellationToken)
    {
        if (await members.HasOverlappingMembershipAsync(
            command.MixedCommissionId, command.EmployeeId, command.MemberFrom, command.MemberTo, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.mixedCommissionMember.employeeId.overlappingMembership");
        }

        var member = new MixedCommissionMember
        {
            MixedCommissionId = command.MixedCommissionId,
            EmployeeId = command.EmployeeId,
            RepresentedSide = RepresentedSides.Parse(command.RepresentedSide),
            Position = CommissionPositions.Parse(command.Position),
            MemberFrom = command.MemberFrom,
            MemberTo = command.MemberTo,
        };

        members.Add(member);

        return member.Adapt<MixedCommissionMemberResult>();
    }
}
