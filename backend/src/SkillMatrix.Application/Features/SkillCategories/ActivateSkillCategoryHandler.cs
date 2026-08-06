using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Restores a deactivated skill category. A category has no parent, so there is no parent-inactive rule to check.</summary>
public sealed class ActivateSkillCategoryHandler : ICommandHandler<ActivateSkillCategoryCommand, SkillCategoryResult>
{
    private readonly ISkillCategoryRepository categories;

    /// <summary>Creates the handler over the skill category repository.</summary>
    /// <param name="categories">Data access for skill categories.</param>
    public ActivateSkillCategoryHandler(ISkillCategoryRepository categories) => this.categories = categories;

    /// <inheritdoc />
    public async ValueTask<SkillCategoryResult> Handle(
        ActivateSkillCategoryCommand command,
        CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SkillCategory), command.Id);

        if (category.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        categories.SetExpectedVersion(category, command.RowVersion);
        category.Activate();
        categories.Update(category);

        return category.Adapt<SkillCategoryResult>();
    }
}
