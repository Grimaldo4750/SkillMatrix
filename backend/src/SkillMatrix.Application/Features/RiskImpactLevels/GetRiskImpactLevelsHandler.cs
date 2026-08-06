using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories.Risk;

namespace SkillMatrix.Application.Features.RiskImpactLevels;

/// <summary>Lists the five impact levels of the risk matrix.</summary>
public sealed class GetRiskImpactLevelsHandler
    : IQueryHandler<GetRiskImpactLevelsQuery, PagedPayload<RiskImpactLevelResult>>
{
    private readonly IRiskImpactLevelRepository levels;

    /// <summary>Creates the handler over the risk impact level repository.</summary>
    /// <param name="levels">Data access for the impact scale.</param>
    public GetRiskImpactLevelsHandler(IRiskImpactLevelRepository levels) => this.levels = levels;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<RiskImpactLevelResult>> Handle(
        GetRiskImpactLevelsQuery query,
        CancellationToken cancellationToken)
    {
        var scale = await levels.GetScaleAsync(cancellationToken);
        var items = scale.Adapt<List<RiskImpactLevelResult>>();

        return new PagedPayload<RiskImpactLevelResult>(items, items.Count, 0, items.Count);
    }
}
