using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Lists training agents for the requested page.</summary>
public sealed class GetTrainingAgentsHandler : IQueryHandler<GetTrainingAgentsQuery, PagedPayload<TrainingAgentResult>>
{
    private readonly ITrainingAgentRepository trainingAgents;

    /// <summary>Creates the handler over the training agent repository.</summary>
    /// <param name="trainingAgents">Data access for whoever delivers training.</param>
    public GetTrainingAgentsHandler(ITrainingAgentRepository trainingAgents) => this.trainingAgents = trainingAgents;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<TrainingAgentResult>> Handle(
        GetTrainingAgentsQuery query,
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

        var page = await trainingAgents.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<TrainingAgentResult>(
            page.Items.Adapt<List<TrainingAgentResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
