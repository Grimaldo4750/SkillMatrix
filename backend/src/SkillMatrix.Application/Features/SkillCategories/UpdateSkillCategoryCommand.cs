using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Replaces the writable fields of a skill category.</summary>
/// <param name="Id">Identifier of the category.</param>
/// <param name="Code">Short code, unique across all categories.</param>
/// <param name="Name">Common name of the category.</param>
/// <param name="Description">Optional explanation of what the category groups.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateSkillCategoryCommand(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    byte[] RowVersion) : ICommand<SkillCategoryResult>, ITenantScopedRequest;
