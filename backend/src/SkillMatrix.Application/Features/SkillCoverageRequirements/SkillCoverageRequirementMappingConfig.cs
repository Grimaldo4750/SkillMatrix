using Mapster;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>
/// The Mapster rule for projecting a coverage requirement into its result shape. The proficiency
/// needs an explicit rule: it is the domain enum on the entity and its name as a plain string on
/// the result, the same convention as every ILUO proficiency on the wire.
/// </summary>
public sealed class SkillCoverageRequirementMappingConfig : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config) =>
        config.NewConfig<SkillCoverageRequirement, SkillCoverageRequirementResult>()
            .Map(dest => dest.MinimumProficiency, src => src.MinimumProficiency.ToString());
}
