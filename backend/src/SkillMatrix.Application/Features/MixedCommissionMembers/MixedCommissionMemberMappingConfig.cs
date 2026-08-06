using Mapster;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>
/// The Mapster rule for projecting a mixed commission member into its result shape. The
/// represented side and the office need explicit rules: both are domain enums on the entity and
/// their names are plain strings on the result.
/// </summary>
public sealed class MixedCommissionMemberMappingConfig : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config) =>
        config.NewConfig<MixedCommissionMember, MixedCommissionMemberResult>()
            .Map(dest => dest.RepresentedSide, src => src.RepresentedSide.ToString())
            .Map(dest => dest.Position, src => src.Position.ToString());
}
