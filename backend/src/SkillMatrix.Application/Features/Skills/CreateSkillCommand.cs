using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>
/// Creates a skill. When <paramref name="IsCritical" /> is <see langword="true" />,
/// <paramref name="CoverageRequirements" /> must carry at least one entry — a critical skill and
/// its first coverage requirement are created together.
/// </summary>
/// <param name="SkillCategoryId">Identifier of the category the skill belongs to.</param>
/// <param name="Code">Short code, unique across all skills.</param>
/// <param name="Name">Common name of the skill.</param>
/// <param name="Description">Optional explanation of what the skill covers.</param>
/// <param name="IsCritical">Whether a shortage of qualified people on this skill stops the line.</param>
/// <param name="Expires">Whether the qualification lapses and has to be renewed.</param>
/// <param name="ValidityMonths">How long the qualification stays valid, in whole months, when it expires.</param>
/// <param name="RequiresCertification">Whether achieving the skill requires a certification document.</param>
/// <param name="CoverageRequirements">Coverage requirements to create alongside a critical skill.</param>
public sealed record CreateSkillCommand(
    Guid SkillCategoryId,
    string Code,
    string Name,
    string? Description,
    bool IsCritical,
    bool Expires,
    int? ValidityMonths,
    bool RequiresCertification,
    IReadOnlyList<CreateSkillCoverageRequirementInput> CoverageRequirements) : ICommand<SkillResult>, ITenantScopedRequest;
