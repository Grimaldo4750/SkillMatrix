using FluentValidation;

namespace SkillMatrix.Application.Features.RiskMatrix;

/// <summary>
/// Validates <see cref="ProvisionRiskMatrixCommand" />. The command carries no fields, so this
/// validator exists to keep the command/handler/validation triple uniform across every use case
/// rather than to enforce a rule.
/// </summary>
public sealed class ProvisionRiskMatrixValidation : AbstractValidator<ProvisionRiskMatrixCommand>
{
}
