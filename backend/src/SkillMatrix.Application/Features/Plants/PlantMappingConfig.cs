using Mapster;
using SkillMatrix.Domain.Entities.Organization;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>
/// The Mapster rule for projecting a work centre into its result shape. Only the taxpayer
/// registry code needs an explicit rule: it is a value object on the entity and a plain string
/// on the result, and Mapster's convention-based matching does not unwrap value objects.
/// </summary>
public sealed class PlantMappingConfig : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config) =>
        config.NewConfig<Plant, PlantResult>()
            .Map(dest => dest.Rfc, src => src.Rfc.Value);
}
