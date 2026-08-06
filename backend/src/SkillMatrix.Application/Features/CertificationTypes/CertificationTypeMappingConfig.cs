using Mapster;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>
/// The Mapster rule for projecting a certification type into its result shape. The issuer
/// category needs an explicit rule: it is the domain enum on the entity and its name as a plain
/// string on the result.
/// </summary>
public sealed class CertificationTypeMappingConfig : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config) =>
        config.NewConfig<CertificationType, CertificationTypeResult>()
            .Map(dest => dest.IssuerCategory, src => src.IssuerCategory.ToString());
}
