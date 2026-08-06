using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Reads one coverage requirement by identifier.</summary>
public sealed class GetSkillCoverageRequirementByIdHandler
    : IQueryHandler<GetSkillCoverageRequirementByIdQuery, SkillCoverageRequirementResult>
{
    private readonly ISkillCoverageRequirementRepository coverageRequirements;

    /// <summary>Creates the handler over the coverage requirement repository.</summary>
    /// <param name="coverageRequirements">Data access for minimum staffing requirements.</param>
    public GetSkillCoverageRequirementByIdHandler(ISkillCoverageRequirementRepository coverageRequirements) =>
        this.coverageRequirements = coverageRequirements;

    /// <inheritdoc />
    public async ValueTask<SkillCoverageRequirementResult> Handle(
        GetSkillCoverageRequirementByIdQuery query,
        CancellationToken cancellationToken)
    {
        var requirement = await coverageRequirements.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SkillCoverageRequirement), query.Id);

        return requirement.Adapt<SkillCoverageRequirementResult>();
    }
}
