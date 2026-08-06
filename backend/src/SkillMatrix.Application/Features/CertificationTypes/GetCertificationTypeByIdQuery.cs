using Mediator;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Reads one certification type by identifier.</summary>
/// <param name="Id">Identifier of the type.</param>
public sealed record GetCertificationTypeByIdQuery(Guid Id) : IQuery<CertificationTypeResult>;
