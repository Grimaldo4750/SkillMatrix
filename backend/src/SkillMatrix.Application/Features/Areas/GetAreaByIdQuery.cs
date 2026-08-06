using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Reads one area by identifier.</summary>
/// <param name="Id">Identifier of the area.</param>
public sealed record GetAreaByIdQuery(Guid Id) : IQuery<AreaResult>, ITenantScopedRequest;
