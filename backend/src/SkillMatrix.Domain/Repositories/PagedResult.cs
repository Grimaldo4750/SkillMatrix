namespace SkillMatrix.Domain.Repositories;

/// <summary>
/// A materialized page of records. Repositories return this rather than a deferred query, so
/// that no query composition escapes the persistence layer.
/// </summary>
/// <typeparam name="T">The kind of record the page contains.</typeparam>
/// <param name="Items">The records on the page.</param>
/// <param name="TotalCount">How many records match the query across all pages.</param>
/// <param name="PageIndex">Zero-based index of the page returned.</param>
/// <param name="PageSize">How many records a full page holds.</param>
public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int PageIndex,
    int PageSize);
