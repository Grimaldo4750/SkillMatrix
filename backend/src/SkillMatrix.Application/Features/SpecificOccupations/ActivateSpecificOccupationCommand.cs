using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>Restores a deactivated official specific occupation to the active state.</summary>
/// <param name="Id">Identifier of the specific occupation.</param>
/// <param name="Reason">Why the specific occupation is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateSpecificOccupationCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<SpecificOccupationResult>, IReasonedCommand;
