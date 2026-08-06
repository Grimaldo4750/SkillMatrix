using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Persistence;

/// <summary>The real wall clock, in coordinated universal time.</summary>
public sealed class SystemClock : IClock
{
    /// <inheritdoc />
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;

    /// <inheritdoc />
    public DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);
}
