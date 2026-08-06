using FluentValidation;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Validates <see cref="GetTrainingAgentByIdQuery" />.</summary>
public sealed class GetTrainingAgentByIdValidation : AbstractValidator<GetTrainingAgentByIdQuery>
{
    /// <summary>Creates the rules for reading one training agent.</summary>
    public GetTrainingAgentByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
