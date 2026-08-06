using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Lists the members of a mixed commission for the requested page.</summary>
public sealed class GetMixedCommissionMembersHandler
    : IQueryHandler<GetMixedCommissionMembersQuery, PagedPayload<MixedCommissionMemberResult>>
{
    private readonly IMixedCommissionMemberRepository members;

    /// <summary>Creates the handler over the mixed commission member repository.</summary>
    /// <param name="members">Data access for members of a mixed commission.</param>
    public GetMixedCommissionMembersHandler(IMixedCommissionMemberRepository members) => this.members = members;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<MixedCommissionMemberResult>> Handle(
        GetMixedCommissionMembersQuery query,
        CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex,
            query.PageSize,
            query.Search,
            query.IsActive,
            query.MixedCommissionId,
            CatalogSortFields.Parse(query.SortBy),
            query.SortDescending);

        var page = await members.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<MixedCommissionMemberResult>(
            page.Items.Adapt<List<MixedCommissionMemberResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
