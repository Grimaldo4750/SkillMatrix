using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Risk;
using SkillMatrix.Domain.Repositories.Risk;

namespace SkillMatrix.Application.Features.RiskImpactLevels;

/// <summary>Replaces the wording and colour token of a impact level. <c>value</c> is never touched.</summary>
public sealed class UpdateRiskImpactLevelHandler
    : ICommandHandler<UpdateRiskImpactLevelCommand, RiskImpactLevelResult>
{
    private readonly IRiskImpactLevelRepository levels;

    /// <summary>Creates the handler over the risk impact level repository.</summary>
    /// <param name="levels">Data access for the impact scale.</param>
    public UpdateRiskImpactLevelHandler(IRiskImpactLevelRepository levels) => this.levels = levels;

    /// <inheritdoc />
    public async ValueTask<RiskImpactLevelResult> Handle(
        UpdateRiskImpactLevelCommand command,
        CancellationToken cancellationToken)
    {
        var level = await levels.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(RiskImpactLevel), command.Id);

        levels.SetExpectedVersion(level, command.RowVersion);

        level.Name = command.Name;
        level.Description = command.Description;
        level.ColorToken = command.ColorToken;

        levels.Update(level);

        return level.Adapt<RiskImpactLevelResult>();
    }
}
