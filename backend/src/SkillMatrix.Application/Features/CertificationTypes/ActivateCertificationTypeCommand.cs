using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Restores a deactivated certification type to the active state.</summary>
/// <param name="Id">Identifier of the type.</param>
/// <param name="Reason">Why the type is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateCertificationTypeCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<CertificationTypeResult>, IReasonedCommand, ITenantScopedRequest;
