namespace SkillMatrix.Api.Contracts.People;

/// <summary>Body of a request to end an employment relationship.</summary>
public sealed class TerminateEmployeeRequest
{
    /// <summary>Date the employment relationship ended.</summary>
    public required DateOnly TerminationDate { get; init; }

    /// <summary>Why the employee is being terminated.</summary>
    public required string Reason { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
