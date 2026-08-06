using FluentValidation;

namespace SkillMatrix.Application.Features.Identity;

/// <summary>
/// Validates <see cref="GetCurrentUserQuery" />. The query carries no fields of its own — the
/// caller is resolved entirely from the request's token — so this validator exists to keep the
/// query/handler/validation triple uniform across every use case rather than to enforce a rule.
/// </summary>
public sealed class GetCurrentUserValidation : AbstractValidator<GetCurrentUserQuery>
{
}
