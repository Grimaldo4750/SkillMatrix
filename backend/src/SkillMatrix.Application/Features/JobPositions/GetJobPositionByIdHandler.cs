using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Reads one job position by identifier.</summary>
public sealed class GetJobPositionByIdHandler : IQueryHandler<GetJobPositionByIdQuery, JobPositionResult>
{
    private readonly IJobPositionRepository jobPositions;

    /// <summary>Creates the handler over the job position repository.</summary>
    /// <param name="jobPositions">Data access for job positions.</param>
    public GetJobPositionByIdHandler(IJobPositionRepository jobPositions) => this.jobPositions = jobPositions;

    /// <inheritdoc />
    public async ValueTask<JobPositionResult> Handle(GetJobPositionByIdQuery query, CancellationToken cancellationToken)
    {
        var jobPosition = await jobPositions.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPosition), query.Id);

        return jobPosition.Adapt<JobPositionResult>();
    }
}
