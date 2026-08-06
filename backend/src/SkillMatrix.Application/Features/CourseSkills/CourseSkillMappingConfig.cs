using Mapster;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>
/// The Mapster rule for projecting a course-skill link into its result shape. The granted
/// proficiency needs an explicit rule: it is the domain enum on the entity and its name as a
/// plain string on the result.
/// </summary>
public sealed class CourseSkillMappingConfig : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config) =>
        config.NewConfig<CourseSkill, CourseSkillResult>()
            .Map(dest => dest.GrantedProficiency, src => src.GrantedProficiency.ToString());
}
