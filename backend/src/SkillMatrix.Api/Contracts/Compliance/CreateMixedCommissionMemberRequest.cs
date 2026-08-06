namespace SkillMatrix.Api.Contracts.Compliance;

/// <summary>Body of a request to add a member to a mixed commission.</summary>
public sealed class CreateMixedCommissionMemberRequest
{
    /// <summary>Identifier of the serving employee.</summary>
    public required Guid EmployeeId { get; init; }

    /// <summary>Which side the member represents.</summary>
    public required string RepresentedSide { get; init; }

    /// <summary>Office the member holds.</summary>
    public required string Position { get; init; }

    /// <summary>First day of membership.</summary>
    public required DateOnly MemberFrom { get; init; }

    /// <summary>Last day of membership, where it has already ended.</summary>
    public DateOnly? MemberTo { get; init; }
}
