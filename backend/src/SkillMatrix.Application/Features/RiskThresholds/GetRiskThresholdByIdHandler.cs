using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Risk;
using SkillMatrix.Domain.Repositories.Risk;

namespace SkillMatrix.Application.Features.RiskThresholds;

/// <summary>Reads one score band by identifier.</summary>
public sealed class GetRiskThresholdByIdHandler : IQueryHandler<GetRiskThresholdByIdQuery, RiskThresholdResult>
{
    private readonly IRiskThresholdRepository thresholds;

    /// <summary>Creates the handler over the risk threshold repository.</summary>
    /// <param name="thresholds">Data access for the score bands of the risk matrix.</param>
    public GetRiskThresholdByIdHandler(IRiskThresholdRepository thresholds) => this.thresholds = thresholds;

    /// <inheritdoc />
    public async ValueTask<RiskThresholdResult> Handle(GetRiskThresholdByIdQuery query, CancellationToken cancellationToken)
    {
        var threshold = await thresholds.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(RiskThreshold), query.Id);

        return threshold.Adapt<RiskThresholdResult>();
    }
}
