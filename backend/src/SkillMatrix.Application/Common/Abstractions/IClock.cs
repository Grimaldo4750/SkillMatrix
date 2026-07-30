namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>
/// The source of the current instant. Every instant the system records comes from here and is
/// expressed in coordinated universal time; the backend performs no time-zone conversion.
/// </summary>
public interface IClock
{
    /// <summary>The current instant, in coordinated universal time.</summary>
    DateTimeOffset UtcNow { get; }

    /// <summary>The current date in coordinated universal time.</summary>
    DateOnly Today { get; }
}
