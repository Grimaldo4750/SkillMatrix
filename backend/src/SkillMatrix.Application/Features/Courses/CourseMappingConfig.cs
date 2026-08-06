using Mapster;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>
/// The Mapster rule for projecting a course into its result shape. The modality needs an
/// explicit rule: it is the domain enum on the entity and its name as a plain string on the
/// result.
/// </summary>
public sealed class CourseMappingConfig : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config) =>
        config.NewConfig<Course, CourseResult>()
            .Map(dest => dest.Modality, src => src.Modality.ToString());
}
