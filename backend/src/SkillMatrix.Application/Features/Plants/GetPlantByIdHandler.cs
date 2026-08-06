using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>Reads one work centre by identifier.</summary>
public sealed class GetPlantByIdHandler : IQueryHandler<GetPlantByIdQuery, PlantResult>
{
    private readonly IPlantRepository plants;

    /// <summary>Creates the handler over the plant repository.</summary>
    /// <param name="plants">Data access for work centres.</param>
    public GetPlantByIdHandler(IPlantRepository plants) => this.plants = plants;

    /// <inheritdoc />
    public async ValueTask<PlantResult> Handle(GetPlantByIdQuery query, CancellationToken cancellationToken)
    {
        var plant = await plants.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Plant), query.Id);

        return plant.Adapt<PlantResult>();
    }
}
