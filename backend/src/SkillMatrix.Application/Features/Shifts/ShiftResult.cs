namespace SkillMatrix.Application.Features.Shifts;

/// <summary>A working schedule of a work centre, as returned to a caller.</summary>
/// <param name="Id">Identifier of the shift.</param>
/// <param name="PlantId">Identifier of the plant the shift is operated at.</param>
/// <param name="Code">Short code, unique within the plant.</param>
/// <param name="Name">Common name of the shift.</param>
/// <param name="StartTime">Local clock time at which the shift starts.</param>
/// <param name="EndTime">Local clock time at which the shift ends.</param>
/// <param name="CrossesMidnight">Whether the shift ends on the day after it starts.</param>
/// <param name="IsActive">Whether the shift is currently active.</param>
/// <param name="CreatedOn">Instant the shift was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record ShiftResult(
    Guid Id,
    Guid PlantId,
    string Code,
    string Name,
    TimeOnly StartTime,
    TimeOnly EndTime,
    bool CrossesMidnight,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
