using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.RiskProbabilityLevels;

/// <summary>
/// Replaces the wording and colour token of a probability level. <c>value</c> is immutable and
/// is not part of this command at all.
/// </summary>
/// <param name="Id">Identifier of the level.</param>
/// <param name="Name">Name shown for the level.</param>
/// <param name="Description">Explanation of when the level applies.</param>
/// <param name="ColorToken">Design-system colour token used to render the level.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateRiskProbabilityLevelCommand(
    Guid Id,
    string Name,
    string? Description,
    string ColorToken,
    byte[] RowVersion) : ICommand<RiskProbabilityLevelResult>, ITenantScopedRequest;
