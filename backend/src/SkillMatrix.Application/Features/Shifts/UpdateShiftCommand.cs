using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Replaces the writable fields of a shift.</summary>
/// <param name="Id">Identifier of the shift.</param>
/// <param name="PlantId">Identifier of the plant the shift is operated at.</param>
/// <param name="Code">Short code, unique within the plant.</param>
/// <param name="Name">Common name of the shift.</param>
/// <param name="StartTime">Local clock time at which the shift starts.</param>
/// <param name="EndTime">Local clock time at which the shift ends.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateShiftCommand(
    Guid Id,
    Guid PlantId,
    string Code,
    string Name,
    TimeOnly StartTime,
    TimeOnly EndTime,
    byte[] RowVersion) : ICommand<ShiftResult>, ITenantScopedRequest;
