using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>Removes a skill that no other record references.</summary>
/// <param name="Id">Identifier of the skill.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeleteSkillCommand(Guid Id, byte[] RowVersion) : ICommand<Unit>, ITenantScopedRequest;
