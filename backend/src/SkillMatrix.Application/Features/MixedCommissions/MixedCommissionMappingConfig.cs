using Mapster;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>
/// The Mapster rule for projecting a mixed commission into its result shape. The status needs
/// an explicit rule: it is the domain enum on the entity and its name as a plain string on the
/// result.
/// </summary>
public sealed class MixedCommissionMappingConfig : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config) =>
        config.NewConfig<MixedCommission, MixedCommissionResult>()
            .Map(dest => dest.Status, src => src.Status.ToString());
}
