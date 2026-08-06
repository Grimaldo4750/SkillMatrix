using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Restores a deactivated job position, rejecting the request when its department is inactive.</summary>
public sealed class ActivateJobPositionHandler : ICommandHandler<ActivateJobPositionCommand, JobPositionResult>
{
    private readonly IJobPositionRepository jobPositions;
    private readonly IDepartmentRepository departments;

    /// <summary>Creates the handler over the job position and department repositories.</summary>
    /// <param name="jobPositions">Data access for job positions.</param>
    /// <param name="departments">Data access for departments, used to check the parent's state.</param>
    public ActivateJobPositionHandler(IJobPositionRepository jobPositions, IDepartmentRepository departments)
    {
        this.jobPositions = jobPositions;
        this.departments = departments;
    }

    /// <inheritdoc />
    public async ValueTask<JobPositionResult> Handle(
        ActivateJobPositionCommand command,
        CancellationToken cancellationToken)
    {
        var jobPosition = await jobPositions.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPosition), command.Id);

        if (jobPosition.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        var department = await departments.GetByIdAsync(jobPosition.DepartmentId, cancellationToken);

        if (department is null || !department.IsActive)
        {
            throw new BusinessRuleViolationException("error.catalog.parentIsInactive");
        }

        jobPositions.SetExpectedVersion(jobPosition, command.RowVersion);
        jobPosition.Activate();
        jobPositions.Update(jobPosition);

        return jobPosition.Adapt<JobPositionResult>();
    }
}
