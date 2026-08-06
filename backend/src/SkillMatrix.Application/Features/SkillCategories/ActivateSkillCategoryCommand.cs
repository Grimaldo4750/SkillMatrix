using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Restores a deactivated skill category to the active state.</summary>
/// <param name="Id">Identifier of the category.</param>
/// <param name="Reason">Why the category is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateSkillCategoryCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<SkillCategoryResult>, IReasonedCommand, ITenantScopedRequest;
