using Mapster;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>
/// The Mapster rule for projecting an awareness topic into its result shape. The job positions
/// need an explicit rule: the entity carries the full related entities while the result carries
/// only their identifiers.
/// </summary>
public sealed class AwarenessTopicMappingConfig : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config) =>
        config.NewConfig<AwarenessTopic, AwarenessTopicResult>()
            .Map(dest => dest.JobPositionIds, src => src.JobPositions.Select(jobPosition => jobPosition.Id).ToList());
}
