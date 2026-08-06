using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Validates the paging and sort arguments of <see cref="GetCourseSkillsQuery" />.</summary>
public sealed class GetCourseSkillsValidation : AbstractValidator<GetCourseSkillsQuery>
{
    /// <summary>Creates the rules for listing the skills a course grants.</summary>
    public GetCourseSkillsValidation()
    {
        RuleFor(query => query.CourseId).NotEmpty().WithMessage("validation.catalog.parentId.required");
        RuleFor(query => query.PageIndex).GreaterThanOrEqualTo(0).WithMessage("validation.catalog.pageIndex.invalid");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 200).WithMessage("validation.catalog.pageSize.invalid");
        RuleFor(query => query.SortBy).Must(CatalogSortFields.IsKnown).WithMessage("validation.catalog.sortBy.unknown");
    }
}
