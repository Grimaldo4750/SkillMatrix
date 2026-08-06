using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Removes a job position level that no other record references.</summary>
/// <param name="Id">Identifier of the level.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeleteJobPositionLevelCommand(Guid Id, byte[] RowVersion) : ICommand<Unit>, ITenantScopedRequest;
