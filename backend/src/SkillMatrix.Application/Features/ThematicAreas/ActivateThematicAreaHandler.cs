using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.ThematicAreas;

/// <summary>Restores a deactivated official thematic area. A thematic area has no parent, so there is no parent-inactive rule to check.</summary>
public sealed class ActivateThematicAreaHandler : ICommandHandler<ActivateThematicAreaCommand, ThematicAreaResult>
{
    private readonly IThematicAreaRepository thematicAreas;

    /// <summary>Creates the handler over the thematic area repository.</summary>
    /// <param name="thematicAreas">Data access for the official thematic-area catalog.</param>
    public ActivateThematicAreaHandler(IThematicAreaRepository thematicAreas) => this.thematicAreas = thematicAreas;

    /// <inheritdoc />
    public async ValueTask<ThematicAreaResult> Handle(ActivateThematicAreaCommand command, CancellationToken cancellationToken)
    {
        var thematicArea = await thematicAreas.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ThematicArea), command.Id);

        if (thematicArea.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        thematicAreas.SetExpectedVersion(thematicArea, command.RowVersion);
        thematicArea.Activate();
        thematicAreas.Update(thematicArea);

        return thematicArea.Adapt<ThematicAreaResult>();
    }
}
