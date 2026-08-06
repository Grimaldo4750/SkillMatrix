using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>Deactivates an official specific occupation. The row is never removed.</summary>
/// <param name="Id">Identifier of the specific occupation.</param>
/// <param name="Reason">Why the specific occupation is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateSpecificOccupationCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<SpecificOccupationResult>, IReasonedCommand;
