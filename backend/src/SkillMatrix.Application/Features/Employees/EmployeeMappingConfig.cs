using Mapster;
using SkillMatrix.Domain.Entities.People;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>
/// The Mapster rule for projecting a worker into its result shape. The three identifier value
/// objects need an explicit rule because Mapster's convention-based matching does not unwrap
/// them.
/// </summary>
public sealed class EmployeeMappingConfig : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config) =>
        config.NewConfig<Employee, EmployeeResult>()
            .Map(dest => dest.Curp, src => src.Curp.Value)
            .Map(dest => dest.Rfc, src => src.Rfc.Value)
            .Map(dest => dest.SocialSecurityNumber, src => src.SocialSecurityNumber.Value);
}
