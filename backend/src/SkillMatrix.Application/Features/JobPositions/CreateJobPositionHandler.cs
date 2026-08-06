using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Creates a job position, rejecting a code already in use within the department.</summary>
public sealed class CreateJobPositionHandler : ICommandHandler<CreateJobPositionCommand, JobPositionResult>
{
    private readonly IJobPositionRepository jobPositions;

    /// <summary>Creates the handler over the job position repository.</summary>
    /// <param name="jobPositions">Data access for job positions.</param>
    public CreateJobPositionHandler(IJobPositionRepository jobPositions) => this.jobPositions = jobPositions;

    /// <inheritdoc />
    public async ValueTask<JobPositionResult> Handle(CreateJobPositionCommand command, CancellationToken cancellationToken)
    {
        if (await jobPositions.CodeExistsAsync(command.Code, command.DepartmentId, null, cancellationToken))
        {
            throw new ConflictException("validation.jobPosition.code.notUnique");
        }

        var jobPosition = new JobPosition
        {
            DepartmentId = command.DepartmentId,
            Code = command.Code,
            Name = command.Name,
            Description = command.Description,
        };

        jobPositions.Add(jobPosition);

        return jobPosition.Adapt<JobPositionResult>();
    }
}
