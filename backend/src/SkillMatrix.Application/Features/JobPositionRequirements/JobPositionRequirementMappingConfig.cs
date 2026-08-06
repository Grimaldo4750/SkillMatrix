using Mapster;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>
/// The Mapster rule for projecting a job position requirement into its result shape. The
/// minimum proficiency needs an explicit rule: it is the domain enum on the entity and its name
/// as a plain string on the result.
/// </summary>
public sealed class JobPositionRequirementMappingConfig : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config) =>
        config.NewConfig<JobPositionRequirement, JobPositionRequirementResult>()
            .Map(dest => dest.MinimumProficiency, src => src.MinimumProficiency.ToString());
}
