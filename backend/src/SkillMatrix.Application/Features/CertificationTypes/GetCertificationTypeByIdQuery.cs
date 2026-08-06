using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Reads one certification type by identifier.</summary>
/// <param name="Id">Identifier of the type.</param>
public sealed record GetCertificationTypeByIdQuery(Guid Id) : IQuery<CertificationTypeResult>, ITenantScopedRequest;
