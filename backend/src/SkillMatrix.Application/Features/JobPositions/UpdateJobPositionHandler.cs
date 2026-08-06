using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Replaces the writable fields of a job position, rejecting a code already in use.</summary>
public sealed class UpdateJobPositionHandler : ICommandHandler<UpdateJobPositionCommand, JobPositionResult>
{
    private readonly IJobPositionRepository jobPositions;

    /// <summary>Creates the handler over the job position repository.</summary>
    /// <param name="jobPositions">Data access for job positions.</param>
    public UpdateJobPositionHandler(IJobPositionRepository jobPositions) => this.jobPositions = jobPositions;

    /// <inheritdoc />
    public async ValueTask<JobPositionResult> Handle(UpdateJobPositionCommand command, CancellationToken cancellationToken)
    {
        var jobPosition = await jobPositions.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPosition), command.Id);

        if (await jobPositions.CodeExistsAsync(command.Code, command.DepartmentId, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.jobPosition.code.notUnique");
        }

        jobPositions.SetExpectedVersion(jobPosition, command.RowVersion);

        jobPosition.DepartmentId = command.DepartmentId;
        jobPosition.Code = command.Code;
        jobPosition.Name = command.Name;
        jobPosition.Description = command.Description;

        jobPositions.Update(jobPosition);

        return jobPosition.Adapt<JobPositionResult>();
    }
}
