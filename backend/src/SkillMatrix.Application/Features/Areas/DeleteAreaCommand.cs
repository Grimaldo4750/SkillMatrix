using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>
/// Removes an area that no other record references. Areas are not regulated, so this operation
/// is permitted once the dependency check clears — unlike a plant, which never allows it.
/// </summary>
/// <param name="Id">Identifier of the area.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeleteAreaCommand(Guid Id, byte[] RowVersion) : ICommand<Unit>, ITenantScopedRequest;
