using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Creates a grouping of related skills.</summary>
/// <param name="Code">Short code, unique across all categories.</param>
/// <param name="Name">Common name of the category.</param>
/// <param name="Description">Optional explanation of what the category groups.</param>
public sealed record CreateSkillCategoryCommand(string Code, string Name, string? Description)
    : ICommand<SkillCategoryResult>, ITenantScopedRequest;
