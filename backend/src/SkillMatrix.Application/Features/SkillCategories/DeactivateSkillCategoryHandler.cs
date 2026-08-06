using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>
/// Deactivates a skill category, rejecting the request when it is already inactive or when
/// active skills still reference it.
/// </summary>
public sealed class DeactivateSkillCategoryHandler
    : ICommandHandler<DeactivateSkillCategoryCommand, SkillCategoryResult>
{
    private readonly ISkillCategoryRepository categories;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the skill category repository and the dependency guard.</summary>
    /// <param name="categories">Data access for skill categories.</param>
    /// <param name="dependencyGuard">Resolves what actively references the category.</param>
    public DeactivateSkillCategoryHandler(ISkillCategoryRepository categories, IDependencyGuard dependencyGuard)
    {
        this.categories = categories;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<SkillCategoryResult> Handle(
        DeactivateSkillCategoryCommand command,
        CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SkillCategory), command.Id);

        if (!category.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<SkillCategory>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        categories.SetExpectedVersion(category, command.RowVersion);
        category.Deactivate();
        categories.Update(category);

        return category.Adapt<SkillCategoryResult>();
    }
}
