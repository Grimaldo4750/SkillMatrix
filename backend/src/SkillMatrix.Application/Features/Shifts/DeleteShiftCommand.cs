using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Removes a shift that no other record references.</summary>
/// <param name="Id">Identifier of the shift.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeleteShiftCommand(Guid Id, byte[] RowVersion) : ICommand<Unit>, ITenantScopedRequest;
