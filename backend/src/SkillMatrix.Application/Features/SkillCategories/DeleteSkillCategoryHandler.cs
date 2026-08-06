using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Removes a skill category, rejecting the request when any record still references it.</summary>
public sealed class DeleteSkillCategoryHandler : ICommandHandler<DeleteSkillCategoryCommand, Unit>
{
    private readonly ISkillCategoryRepository categories;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the skill category repository and the dependency guard.</summary>
    /// <param name="categories">Data access for skill categories.</param>
    /// <param name="dependencyGuard">Resolves what actively references the category.</param>
    public DeleteSkillCategoryHandler(ISkillCategoryRepository categories, IDependencyGuard dependencyGuard)
    {
        this.categories = categories;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<Unit> Handle(DeleteSkillCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SkillCategory), command.Id);

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<SkillCategory>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        categories.SetExpectedVersion(category, command.RowVersion);
        categories.Remove(category);

        return Unit.Value;
    }
}
