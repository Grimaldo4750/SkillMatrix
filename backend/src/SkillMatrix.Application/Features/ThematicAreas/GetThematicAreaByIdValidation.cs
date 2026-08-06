using FluentValidation;

namespace SkillMatrix.Application.Features.ThematicAreas;

/// <summary>Validates <see cref="GetThematicAreaByIdQuery" />.</summary>
public sealed class GetThematicAreaByIdValidation : AbstractValidator<GetThematicAreaByIdQuery>
{
    /// <summary>Creates the rules for reading one official thematic area.</summary>
    public GetThematicAreaByIdValidation() =>
        RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
