using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>Reads one skill by identifier.</summary>
/// <param name="Id">Identifier of the skill.</param>
public sealed record GetSkillByIdQuery(Guid Id) : IQuery<SkillResult>, ITenantScopedRequest;
