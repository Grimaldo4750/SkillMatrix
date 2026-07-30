namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>
/// Implemented by a command that must state why it was issued. Deactivation and activation
/// carry a reason, which the audit trail records and which never travels in a URL because it is
/// free text that may contain personal data.
/// </summary>
public interface IReasonedCommand
{
    /// <summary>Why the caller issued the operation.</summary>
    string Reason { get; }
}
