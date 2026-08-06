using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Lists awareness topics for the requested page.</summary>
public sealed class GetAwarenessTopicsHandler : IQueryHandler<GetAwarenessTopicsQuery, PagedPayload<AwarenessTopicResult>>
{
    private readonly IAwarenessTopicRepository awarenessTopics;

    /// <summary>Creates the handler over the awareness topic repository.</summary>
    /// <param name="awarenessTopics">Data access for awareness topics.</param>
    public GetAwarenessTopicsHandler(IAwarenessTopicRepository awarenessTopics) => this.awarenessTopics = awarenessTopics;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<AwarenessTopicResult>> Handle(
        GetAwarenessTopicsQuery query,
        CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex,
            query.PageSize,
            query.Search,
            query.IsActive,
            ParentId: null,
            CatalogSortFields.Parse(query.SortBy),
            query.SortDescending);

        var page = await awarenessTopics.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<AwarenessTopicResult>(
            page.Items.Adapt<List<AwarenessTopicResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
