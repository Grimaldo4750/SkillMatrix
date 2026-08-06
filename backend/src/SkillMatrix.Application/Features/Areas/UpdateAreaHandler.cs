using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Replaces the writable fields of an area, rejecting a code already in use.</summary>
public sealed class UpdateAreaHandler : ICommandHandler<UpdateAreaCommand, AreaResult>
{
    private readonly IAreaRepository areas;

    /// <summary>Creates the handler over the area repository.</summary>
    /// <param name="areas">Data access for areas.</param>
    public UpdateAreaHandler(IAreaRepository areas) => this.areas = areas;

    /// <inheritdoc />
    public async ValueTask<AreaResult> Handle(UpdateAreaCommand command, CancellationToken cancellationToken)
    {
        var area = await areas.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Area), command.Id);

        if (await areas.CodeExistsAsync(command.Code, command.PlantId, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.area.code.notUnique");
        }

        areas.SetExpectedVersion(area, command.RowVersion);

        area.PlantId = command.PlantId;
        area.Code = command.Code;
        area.Name = command.Name;
        area.Description = command.Description;

        areas.Update(area);

        return area.Adapt<AreaResult>();
    }
}
