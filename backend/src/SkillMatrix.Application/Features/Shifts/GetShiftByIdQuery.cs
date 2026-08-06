using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Reads one shift by identifier.</summary>
/// <param name="Id">Identifier of the shift.</param>
public sealed record GetShiftByIdQuery(Guid Id) : IQuery<ShiftResult>, ITenantScopedRequest;
