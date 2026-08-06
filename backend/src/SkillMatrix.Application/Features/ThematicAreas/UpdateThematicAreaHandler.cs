using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.ThematicAreas;

/// <summary>
/// Updates the English label of an official thematic area, refusing any attempt to write the
/// official code or wording.
/// </summary>
public sealed class UpdateThematicAreaHandler : ICommandHandler<UpdateThematicAreaCommand, ThematicAreaResult>
{
    private readonly IThematicAreaRepository thematicAreas;

    /// <summary>Creates the handler over the thematic area repository.</summary>
    /// <param name="thematicAreas">Data access for the official thematic-area catalog.</param>
    public UpdateThematicAreaHandler(IThematicAreaRepository thematicAreas) => this.thematicAreas = thematicAreas;

    /// <inheritdoc />
    public async ValueTask<ThematicAreaResult> Handle(UpdateThematicAreaCommand command, CancellationToken cancellationToken)
    {
        if (command.OfficialCode is not null || command.OfficialName is not null)
        {
            throw new ForbiddenException("error.officialCatalog.officialFieldsAreImmutable");
        }

        var thematicArea = await thematicAreas.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ThematicArea), command.Id);

        thematicAreas.SetExpectedVersion(thematicArea, command.RowVersion);
        thematicArea.EnglishLabel = command.EnglishLabel;
        thematicAreas.Update(thematicArea);

        return thematicArea.Adapt<ThematicAreaResult>();
    }
}
