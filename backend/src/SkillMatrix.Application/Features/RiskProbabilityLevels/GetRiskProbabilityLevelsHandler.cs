using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories.Risk;

namespace SkillMatrix.Application.Features.RiskProbabilityLevels;

/// <summary>Lists the five probability levels of the risk matrix.</summary>
public sealed class GetRiskProbabilityLevelsHandler
    : IQueryHandler<GetRiskProbabilityLevelsQuery, PagedPayload<RiskProbabilityLevelResult>>
{
    private readonly IRiskProbabilityLevelRepository levels;

    /// <summary>Creates the handler over the risk probability level repository.</summary>
    /// <param name="levels">Data access for the probability scale.</param>
    public GetRiskProbabilityLevelsHandler(IRiskProbabilityLevelRepository levels) => this.levels = levels;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<RiskProbabilityLevelResult>> Handle(
        GetRiskProbabilityLevelsQuery query,
        CancellationToken cancellationToken)
    {
        var scale = await levels.GetScaleAsync(cancellationToken);
        var items = scale.Adapt<List<RiskProbabilityLevelResult>>();

        return new PagedPayload<RiskProbabilityLevelResult>(items, items.Count, 0, items.Count);
    }
}
