using Mapster;
using Mediator;
using SkillMatrix.Domain.Entities.Risk;
using SkillMatrix.Domain.Repositories.Risk;

namespace SkillMatrix.Application.Features.RiskThresholds;

/// <summary>Replaces the whole set of risk thresholds atomically, in one transaction.</summary>
public sealed class ReplaceRiskThresholdsHandler
    : ICommandHandler<ReplaceRiskThresholdsCommand, IReadOnlyList<RiskThresholdResult>>
{
    private readonly IRiskThresholdRepository thresholds;

    /// <summary>Creates the handler over the risk threshold repository.</summary>
    /// <param name="thresholds">Data access for the score bands of the risk matrix.</param>
    public ReplaceRiskThresholdsHandler(IRiskThresholdRepository thresholds) => this.thresholds = thresholds;

    /// <inheritdoc />
    public async ValueTask<IReadOnlyList<RiskThresholdResult>> Handle(
        ReplaceRiskThresholdsCommand command,
        CancellationToken cancellationToken)
    {
        var existing = await thresholds.GetSetAsync(cancellationToken);

        var replacement = command.Thresholds.Select(input => new RiskThreshold
        {
            MinimumScore = input.MinimumScore,
            MaximumScore = input.MaximumScore,
            RiskLevelName = input.RiskLevelName,
            ColorToken = input.ColorToken,
        }).ToList();

        thresholds.ReplaceSet(existing, replacement);

        return replacement.Adapt<List<RiskThresholdResult>>();
    }
}
