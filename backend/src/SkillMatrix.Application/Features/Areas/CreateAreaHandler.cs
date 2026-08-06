using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Creates an area, rejecting a code already in use within the plant.</summary>
public sealed class CreateAreaHandler : ICommandHandler<CreateAreaCommand, AreaResult>
{
    private readonly IAreaRepository areas;

    /// <summary>Creates the handler over the area repository.</summary>
    /// <param name="areas">Data access for areas.</param>
    public CreateAreaHandler(IAreaRepository areas) => this.areas = areas;

    /// <inheritdoc />
    public async ValueTask<AreaResult> Handle(CreateAreaCommand command, CancellationToken cancellationToken)
    {
        if (await areas.CodeExistsAsync(command.Code, command.PlantId, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.area.code.notUnique");
        }

        var area = new Area
        {
            PlantId = command.PlantId,
            Code = command.Code,
            Name = command.Name,
            Description = command.Description,
        };

        areas.Add(area);

        return area.Adapt<AreaResult>();
    }
}
