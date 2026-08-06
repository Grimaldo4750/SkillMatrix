using Mediator;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>Lists official specific occupations, filtered, sorted, and paged.</summary>
/// <param name="PageIndex">Zero-based index of the page to return.</param>
/// <param name="PageSize">How many records the page should hold.</param>
/// <param name="Search">Free text matched against the official code and Spanish wording.</param>
/// <param name="IsActive">Restricts the result to one active state when supplied.</param>
/// <param name="SortBy">Accepted for shape consistency; the catalog always sorts by official code.</param>
/// <param name="SortDescending">Whether to order from highest to lowest.</param>
public sealed record GetSpecificOccupationsQuery(
    int PageIndex,
    int PageSize,
    string? Search,
    bool? IsActive,
    string? SortBy,
    bool SortDescending) : IQuery<PagedPayload<SpecificOccupationResult>>;
