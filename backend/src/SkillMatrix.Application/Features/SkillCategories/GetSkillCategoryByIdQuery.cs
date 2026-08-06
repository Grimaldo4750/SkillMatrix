using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Reads one skill category by identifier.</summary>
/// <param name="Id">Identifier of the category.</param>
public sealed record GetSkillCategoryByIdQuery(Guid Id) : IQuery<SkillCategoryResult>, ITenantScopedRequest;
