using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Removes a skill category that no other record references.</summary>
/// <param name="Id">Identifier of the category.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeleteSkillCategoryCommand(Guid Id, byte[] RowVersion) : ICommand<Unit>, ITenantScopedRequest;
