namespace SkillMatrix.Application.Common.Responses;

/// <summary>The payload every catalog listing carries: one page and the totals around it.</summary>
/// <typeparam name="T">The kind of record the page contains.</typeparam>
/// <param name="Items">The records on the page.</param>
/// <param name="TotalCount">How many records match across all pages.</param>
/// <param name="PageIndex">Zero-based index of the page returned.</param>
/// <param name="PageSize">How many records a full page holds.</param>
public sealed record PagedPayload<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int PageIndex,
    int PageSize);
