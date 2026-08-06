using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.ThematicAreas;

/// <summary>Reads one official thematic area by identifier.</summary>
public sealed class GetThematicAreaByIdHandler : IQueryHandler<GetThematicAreaByIdQuery, ThematicAreaResult>
{
    private readonly IThematicAreaRepository thematicAreas;

    /// <summary>Creates the handler over the thematic area repository.</summary>
    /// <param name="thematicAreas">Data access for the official thematic-area catalog.</param>
    public GetThematicAreaByIdHandler(IThematicAreaRepository thematicAreas) => this.thematicAreas = thematicAreas;

    /// <inheritdoc />
    public async ValueTask<ThematicAreaResult> Handle(GetThematicAreaByIdQuery query, CancellationToken cancellationToken)
    {
        var thematicArea = await thematicAreas.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ThematicArea), query.Id);

        return thematicArea.Adapt<ThematicAreaResult>();
    }
}
