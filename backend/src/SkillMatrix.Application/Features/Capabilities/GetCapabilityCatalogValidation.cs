using FluentValidation;

namespace SkillMatrix.Application.Features.Capabilities;

/// <summary>
/// Validates <see cref="GetCapabilityCatalogQuery" />. The query carries no fields of its own,
/// so this validator exists to keep the query/handler/validation triple uniform across every use
/// case rather than to enforce a rule.
/// </summary>
public sealed class GetCapabilityCatalogValidation : AbstractValidator<GetCapabilityCatalogQuery>
{
}
