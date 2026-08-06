using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Replaces the writable fields of a skill category, rejecting a code already in use.</summary>
public sealed class UpdateSkillCategoryHandler : ICommandHandler<UpdateSkillCategoryCommand, SkillCategoryResult>
{
    private readonly ISkillCategoryRepository categories;

    /// <summary>Creates the handler over the skill category repository.</summary>
    /// <param name="categories">Data access for skill categories.</param>
    public UpdateSkillCategoryHandler(ISkillCategoryRepository categories) => this.categories = categories;

    /// <inheritdoc />
    public async ValueTask<SkillCategoryResult> Handle(
        UpdateSkillCategoryCommand command,
        CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SkillCategory), command.Id);

        if (await categories.CodeExistsAsync(command.Code, scopeId: null, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.skillCategory.code.notUnique");
        }

        categories.SetExpectedVersion(category, command.RowVersion);

        category.Code = command.Code;
        category.Name = command.Name;
        category.Description = command.Description;

        categories.Update(category);

        return category.Adapt<SkillCategoryResult>();
    }
}
