using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Creates a skill category, rejecting a code already in use.</summary>
public sealed class CreateSkillCategoryHandler : ICommandHandler<CreateSkillCategoryCommand, SkillCategoryResult>
{
    private readonly ISkillCategoryRepository categories;

    /// <summary>Creates the handler over the skill category repository.</summary>
    /// <param name="categories">Data access for skill categories.</param>
    public CreateSkillCategoryHandler(ISkillCategoryRepository categories) => this.categories = categories;

    /// <inheritdoc />
    public async ValueTask<SkillCategoryResult> Handle(
        CreateSkillCategoryCommand command,
        CancellationToken cancellationToken)
    {
        if (await categories.CodeExistsAsync(command.Code, scopeId: null, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.skillCategory.code.notUnique");
        }

        var category = new SkillCategory
        {
            Code = command.Code,
            Name = command.Name,
            Description = command.Description,
        };

        categories.Add(category);

        return category.Adapt<SkillCategoryResult>();
    }
}
