using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Reads one mixed commission member by identifier.</summary>
public sealed class GetMixedCommissionMemberByIdHandler
    : IQueryHandler<GetMixedCommissionMemberByIdQuery, MixedCommissionMemberResult>
{
    private readonly IMixedCommissionMemberRepository members;

    /// <summary>Creates the handler over the mixed commission member repository.</summary>
    /// <param name="members">Data access for members of a mixed commission.</param>
    public GetMixedCommissionMemberByIdHandler(IMixedCommissionMemberRepository members) => this.members = members;

    /// <inheritdoc />
    public async ValueTask<MixedCommissionMemberResult> Handle(
        GetMixedCommissionMemberByIdQuery query,
        CancellationToken cancellationToken)
    {
        var member = await members.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(MixedCommissionMember), query.Id);

        return member.Adapt<MixedCommissionMemberResult>();
    }
}
