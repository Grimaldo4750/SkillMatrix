using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.ThematicAreas;

/// <summary>Restores a deactivated official thematic area to the active state.</summary>
/// <param name="Id">Identifier of the thematic area.</param>
/// <param name="Reason">Why the thematic area is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateThematicAreaCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<ThematicAreaResult>, IReasonedCommand;
