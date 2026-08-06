using Mapster;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>
/// The Mapster rule for projecting a training agent into its result shape. The kind and the RFC
/// need explicit rules: the kind is the domain enum and the RFC is a value object, neither of
/// which Mapster's convention-based matching unwraps.
/// </summary>
public sealed class TrainingAgentMappingConfig : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config) =>
        config.NewConfig<TrainingAgent, TrainingAgentResult>()
            .Map(dest => dest.Kind, src => src.Kind.ToString())
            .Map(dest => dest.Rfc, src => src.Rfc == null ? null : src.Rfc.Value.Value);
}
