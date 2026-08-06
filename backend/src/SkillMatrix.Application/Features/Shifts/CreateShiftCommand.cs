using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Creates a shift operated at a work centre.</summary>
/// <param name="PlantId">Identifier of the plant the shift is operated at.</param>
/// <param name="Code">Short code, unique within the plant.</param>
/// <param name="Name">Common name of the shift.</param>
/// <param name="StartTime">Local clock time at which the shift starts.</param>
/// <param name="EndTime">Local clock time at which the shift ends.</param>
public sealed record CreateShiftCommand(Guid PlantId, string Code, string Name, TimeOnly StartTime, TimeOnly EndTime)
    : ICommand<ShiftResult>, ITenantScopedRequest;
