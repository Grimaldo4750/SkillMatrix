using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Risk;
using SkillMatrix.Domain.Repositories.Risk;

namespace SkillMatrix.Application.Features.RiskProbabilityLevels;

/// <summary>Replaces the wording and colour token of a probability level. <c>value</c> is never touched.</summary>
public sealed class UpdateRiskProbabilityLevelHandler
    : ICommandHandler<UpdateRiskProbabilityLevelCommand, RiskProbabilityLevelResult>
{
    private readonly IRiskProbabilityLevelRepository levels;

    /// <summary>Creates the handler over the risk probability level repository.</summary>
    /// <param name="levels">Data access for the probability scale.</param>
    public UpdateRiskProbabilityLevelHandler(IRiskProbabilityLevelRepository levels) => this.levels = levels;

    /// <inheritdoc />
    public async ValueTask<RiskProbabilityLevelResult> Handle(
        UpdateRiskProbabilityLevelCommand command,
        CancellationToken cancellationToken)
    {
        var level = await levels.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(RiskProbabilityLevel), command.Id);

        levels.SetExpectedVersion(level, command.RowVersion);

        level.Name = command.Name;
        level.Description = command.Description;
        level.ColorToken = command.ColorToken;

        levels.Update(level);

        return level.Adapt<RiskProbabilityLevelResult>();
    }
}
