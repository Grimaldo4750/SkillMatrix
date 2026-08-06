namespace SkillMatrix.Api.Contracts.Compliance;

/// <summary>Body of a request to replace the writable fields of a mixed commission member.</summary>
public sealed class UpdateMixedCommissionMemberRequest
{
    /// <summary>Identifier of the serving employee.</summary>
    public required Guid EmployeeId { get; init; }

    /// <summary>Which side the member represents.</summary>
    public required string RepresentedSide { get; init; }

    /// <summary>Office the member holds.</summary>
    public required string Position { get; init; }

    /// <summary>First day of membership.</summary>
    public required DateOnly MemberFrom { get; init; }

    /// <summary>Last day of membership, where it has ended.</summary>
    public DateOnly? MemberTo { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
