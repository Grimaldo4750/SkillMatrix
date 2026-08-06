namespace SkillMatrix.Application.Features.Employees;

/// <summary>One dated placement of an employee, as returned to a caller.</summary>
/// <param name="Id">Identifier of the assignment.</param>
/// <param name="EmployeeId">Identifier of the assigned employee.</param>
/// <param name="JobPositionLevelId">Identifier of the job position level held during the period.</param>
/// <param name="ProductionLineId">Identifier of the production line worked during the period.</param>
/// <param name="ShiftId">Identifier of the shift worked during the period.</param>
/// <param name="EffectiveFrom">First day the assignment was in force.</param>
/// <param name="EffectiveTo">Last day the assignment was in force, absent while current.</param>
/// <param name="ChangeReason">Why the assignment was opened or closed.</param>
/// <param name="CreatedOn">Instant the assignment row was created, in UTC.</param>
public sealed record EmployeeAssignmentResult(
    Guid Id,
    Guid EmployeeId,
    Guid JobPositionLevelId,
    Guid ProductionLineId,
    Guid ShiftId,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo,
    string? ChangeReason,
    DateTimeOffset CreatedOn);
