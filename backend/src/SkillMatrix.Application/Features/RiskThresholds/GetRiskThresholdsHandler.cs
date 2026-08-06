using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories.Risk;

namespace SkillMatrix.Application.Features.RiskThresholds;

/// <summary>Lists the score bands of the risk matrix.</summary>
public sealed class GetRiskThresholdsHandler : IQueryHandler<GetRiskThresholdsQuery, PagedPayload<RiskThresholdResult>>
{
    private readonly IRiskThresholdRepository thresholds;

    /// <summary>Creates the handler over the risk threshold repository.</summary>
    /// <param name="thresholds">Data access for the score bands of the risk matrix.</param>
    public GetRiskThresholdsHandler(IRiskThresholdRepository thresholds) => this.thresholds = thresholds;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<RiskThresholdResult>> Handle(
        GetRiskThresholdsQuery query,
        CancellationToken cancellationToken)
    {
        var set = await thresholds.GetSetAsync(cancellationToken);
        var items = set.Adapt<List<RiskThresholdResult>>();

        return new PagedPayload<RiskThresholdResult>(items, items.Count, 0, items.Count);
    }
}
