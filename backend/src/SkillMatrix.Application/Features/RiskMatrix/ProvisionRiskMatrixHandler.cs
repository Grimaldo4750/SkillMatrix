using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Risk;
using SkillMatrix.Domain.Repositories.Risk;

namespace SkillMatrix.Application.Features.RiskMatrix;

/// <summary>
/// Creates an organization's risk matrix as one complete set.
///
/// It refuses when any part of the matrix already exists rather than filling the gap. A partial
/// matrix means something went wrong that this operation cannot diagnose, and completing it
/// blindly could produce duplicate levels or bands that leave a score covered twice — which the
/// scoring rule cannot resolve. Refusing surfaces the problem instead of compounding it.
/// </summary>
public sealed class ProvisionRiskMatrixHandler : ICommandHandler<ProvisionRiskMatrixCommand, RiskMatrixResult>
{
    private readonly IRiskProbabilityLevelRepository probabilityLevels;
    private readonly IRiskImpactLevelRepository impactLevels;
    private readonly IRiskThresholdRepository thresholds;

    /// <summary>Creates the handler over the three parts of the matrix.</summary>
    /// <param name="probabilityLevels">Data access for the probability scale.</param>
    /// <param name="impactLevels">Data access for the impact scale.</param>
    /// <param name="thresholds">Data access for the score bands.</param>
    public ProvisionRiskMatrixHandler(
        IRiskProbabilityLevelRepository probabilityLevels,
        IRiskImpactLevelRepository impactLevels,
        IRiskThresholdRepository thresholds)
    {
        this.probabilityLevels = probabilityLevels;
        this.impactLevels = impactLevels;
        this.thresholds = thresholds;
    }

    /// <inheritdoc />
    public async ValueTask<RiskMatrixResult> Handle(
        ProvisionRiskMatrixCommand command,
        CancellationToken cancellationToken)
    {
        // Every read here is already restricted to the caller's organization, so an existing
        // matrix belonging to another organization is invisible and cannot block this one.
        var existingProbability = await probabilityLevels.GetScaleAsync(cancellationToken);
        var existingImpact = await impactLevels.GetScaleAsync(cancellationToken);
        var existingThresholds = await thresholds.GetSetAsync(cancellationToken);

        if (existingProbability.Count > 0 || existingImpact.Count > 0 || existingThresholds.Count > 0)
        {
            throw new ConflictException("error.riskMatrix.alreadyProvisioned");
        }

        foreach (var level in RiskMatrixShape.Levels)
        {
            probabilityLevels.Add(new RiskProbabilityLevel
            {
                Value = level.Value,
                Name = level.Name,
                ColorToken = level.ColorToken,
            });

            impactLevels.Add(new RiskImpactLevel
            {
                Value = level.Value,
                Name = level.Name,
                ColorToken = level.ColorToken,
            });
        }

        foreach (var band in RiskMatrixShape.Bands)
        {
            thresholds.Add(new RiskThreshold
            {
                MinimumScore = band.MinimumScore,
                MaximumScore = band.MaximumScore,
                RiskLevelName = band.RiskLevelName,
                ColorToken = band.ColorToken,
            });
        }

        return new RiskMatrixResult(
            RiskMatrixShape.Levels.Count,
            RiskMatrixShape.Levels.Count,
            RiskMatrixShape.Bands.Count);
    }
}
