using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Risk;
using SkillMatrix.Domain.Repositories.Risk;

namespace SkillMatrix.Application.Features.RiskProbabilityLevels;

/// <summary>Reads one probability level by identifier.</summary>
public sealed class GetRiskProbabilityLevelByIdHandler
    : IQueryHandler<GetRiskProbabilityLevelByIdQuery, RiskProbabilityLevelResult>
{
    private readonly IRiskProbabilityLevelRepository levels;

    /// <summary>Creates the handler over the risk probability level repository.</summary>
    /// <param name="levels">Data access for the probability scale.</param>
    public GetRiskProbabilityLevelByIdHandler(IRiskProbabilityLevelRepository levels) => this.levels = levels;

    /// <inheritdoc />
    public async ValueTask<RiskProbabilityLevelResult> Handle(
        GetRiskProbabilityLevelByIdQuery query,
        CancellationToken cancellationToken)
    {
        var level = await levels.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(RiskProbabilityLevel), query.Id);

        return level.Adapt<RiskProbabilityLevelResult>();
    }
}
