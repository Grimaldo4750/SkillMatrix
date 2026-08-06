using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Removes a certification type that no other record references.</summary>
/// <param name="Id">Identifier of the type.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeleteCertificationTypeCommand(Guid Id, byte[] RowVersion) : ICommand<Unit>, ITenantScopedRequest;
