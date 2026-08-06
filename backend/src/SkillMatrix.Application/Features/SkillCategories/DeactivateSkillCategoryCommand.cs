using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Deactivates a skill category. The row is never removed.</summary>
/// <param name="Id">Identifier of the category.</param>
/// <param name="Reason">Why the category is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateSkillCategoryCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<SkillCategoryResult>, IReasonedCommand, ITenantScopedRequest;
