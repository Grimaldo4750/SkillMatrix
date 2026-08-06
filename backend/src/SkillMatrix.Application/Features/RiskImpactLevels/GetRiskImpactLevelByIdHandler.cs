using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Risk;
using SkillMatrix.Domain.Repositories.Risk;

namespace SkillMatrix.Application.Features.RiskImpactLevels;

/// <summary>Reads one impact level by identifier.</summary>
public sealed class GetRiskImpactLevelByIdHandler
    : IQueryHandler<GetRiskImpactLevelByIdQuery, RiskImpactLevelResult>
{
    private readonly IRiskImpactLevelRepository levels;

    /// <summary>Creates the handler over the risk impact level repository.</summary>
    /// <param name="levels">Data access for the impact scale.</param>
    public GetRiskImpactLevelByIdHandler(IRiskImpactLevelRepository levels) => this.levels = levels;

    /// <inheritdoc />
    public async ValueTask<RiskImpactLevelResult> Handle(
        GetRiskImpactLevelByIdQuery query,
        CancellationToken cancellationToken)
    {
        var level = await levels.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(RiskImpactLevel), query.Id);

        return level.Adapt<RiskImpactLevelResult>();
    }
}
