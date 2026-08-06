using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Reads one job position requirement by identifier.</summary>
public sealed class GetJobPositionRequirementByIdHandler
    : IQueryHandler<GetJobPositionRequirementByIdQuery, JobPositionRequirementResult>
{
    private readonly IJobPositionRequirementRepository requirements;

    /// <summary>Creates the handler over the job position requirement repository.</summary>
    /// <param name="requirements">Data access for the requirement profile of a job position level.</param>
    public GetJobPositionRequirementByIdHandler(IJobPositionRequirementRepository requirements) =>
        this.requirements = requirements;

    /// <inheritdoc />
    public async ValueTask<JobPositionRequirementResult> Handle(
        GetJobPositionRequirementByIdQuery query,
        CancellationToken cancellationToken)
    {
        var requirement = await requirements.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPositionRequirement), query.Id);

        return requirement.Adapt<JobPositionRequirementResult>();
    }
}
