using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Reads one job position level by identifier.</summary>
public sealed class GetJobPositionLevelByIdHandler : IQueryHandler<GetJobPositionLevelByIdQuery, JobPositionLevelResult>
{
    private readonly IJobPositionLevelRepository levels;

    /// <summary>Creates the handler over the job position level repository.</summary>
    /// <param name="levels">Data access for job position levels.</param>
    public GetJobPositionLevelByIdHandler(IJobPositionLevelRepository levels) => this.levels = levels;

    /// <inheritdoc />
    public async ValueTask<JobPositionLevelResult> Handle(
        GetJobPositionLevelByIdQuery query,
        CancellationToken cancellationToken)
    {
        var level = await levels.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPositionLevel), query.Id);

        return level.Adapt<JobPositionLevelResult>();
    }
}
