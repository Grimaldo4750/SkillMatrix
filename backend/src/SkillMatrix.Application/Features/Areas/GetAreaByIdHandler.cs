using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Reads one area by identifier.</summary>
public sealed class GetAreaByIdHandler : IQueryHandler<GetAreaByIdQuery, AreaResult>
{
    private readonly IAreaRepository areas;

    /// <summary>Creates the handler over the area repository.</summary>
    /// <param name="areas">Data access for areas.</param>
    public GetAreaByIdHandler(IAreaRepository areas) => this.areas = areas;

    /// <inheritdoc />
    public async ValueTask<AreaResult> Handle(GetAreaByIdQuery query, CancellationToken cancellationToken)
    {
        var area = await areas.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Area), query.Id);

        return area.Adapt<AreaResult>();
    }
}
