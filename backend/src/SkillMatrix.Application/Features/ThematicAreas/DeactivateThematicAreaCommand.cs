using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.ThematicAreas;

/// <summary>Deactivates an official thematic area. The row is never removed.</summary>
/// <param name="Id">Identifier of the thematic area.</param>
/// <param name="Reason">Why the thematic area is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateThematicAreaCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<ThematicAreaResult>, IReasonedCommand;
