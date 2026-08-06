using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Reads one skill category by identifier.</summary>
public sealed class GetSkillCategoryByIdHandler : IQueryHandler<GetSkillCategoryByIdQuery, SkillCategoryResult>
{
    private readonly ISkillCategoryRepository categories;

    /// <summary>Creates the handler over the skill category repository.</summary>
    /// <param name="categories">Data access for skill categories.</param>
    public GetSkillCategoryByIdHandler(ISkillCategoryRepository categories) => this.categories = categories;

    /// <inheritdoc />
    public async ValueTask<SkillCategoryResult> Handle(
        GetSkillCategoryByIdQuery query,
        CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SkillCategory), query.Id);

        return category.Adapt<SkillCategoryResult>();
    }
}
