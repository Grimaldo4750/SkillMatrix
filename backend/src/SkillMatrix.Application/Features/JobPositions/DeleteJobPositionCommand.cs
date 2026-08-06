using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Removes a job position that no other record references.</summary>
/// <param name="Id">Identifier of the job position.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeleteJobPositionCommand(Guid Id, byte[] RowVersion) : ICommand<Unit>, ITenantScopedRequest;
