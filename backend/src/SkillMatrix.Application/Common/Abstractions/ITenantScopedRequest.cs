namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>
/// Marks a command or query that cannot be carried out without knowing which organization it
/// belongs to. The pipeline refuses such a request when no organization was resolved, rather
/// than serving it unpartitioned — a read would span every organization and a write would
/// create a row belonging to none, which the tenant filter then hides from everyone.
/// </summary>
public interface ITenantScopedRequest;
