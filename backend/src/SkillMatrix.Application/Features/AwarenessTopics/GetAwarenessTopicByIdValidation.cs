using FluentValidation;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Validates <see cref="GetAwarenessTopicByIdQuery" />.</summary>
public sealed class GetAwarenessTopicByIdValidation : AbstractValidator<GetAwarenessTopicByIdQuery>
{
    /// <summary>Creates the rules for reading one awareness topic.</summary>
    public GetAwarenessTopicByIdValidation() =>
        RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
