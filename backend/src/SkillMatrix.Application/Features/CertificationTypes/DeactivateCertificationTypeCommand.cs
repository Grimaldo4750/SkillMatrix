using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Deactivates a certification type. The row is never removed.</summary>
/// <param name="Id">Identifier of the type.</param>
/// <param name="Reason">Why the type is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateCertificationTypeCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<CertificationTypeResult>, IReasonedCommand, ITenantScopedRequest;
