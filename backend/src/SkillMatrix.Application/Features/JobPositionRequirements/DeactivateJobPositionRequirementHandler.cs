using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Deactivates a job position requirement, rejecting the request when it is already inactive.</summary>
public sealed class DeactivateJobPositionRequirementHandler
    : ICommandHandler<DeactivateJobPositionRequirementCommand, JobPositionRequirementResult>
{
    private readonly IJobPositionRequirementRepository requirements;

    /// <summary>Creates the handler over the job position requirement repository.</summary>
    /// <param name="requirements">Data access for the requirement profile of a job position level.</param>
    public DeactivateJobPositionRequirementHandler(IJobPositionRequirementRepository requirements) =>
        this.requirements = requirements;

    /// <inheritdoc />
    public async ValueTask<JobPositionRequirementResult> Handle(
        DeactivateJobPositionRequirementCommand command,
        CancellationToken cancellationToken)
    {
        var requirement = await requirements.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPositionRequirement), command.Id);

        if (!requirement.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        requirements.SetExpectedVersion(requirement, command.RowVersion);
        requirement.Deactivate();
        requirements.Update(requirement);

        return requirement.Adapt<JobPositionRequirementResult>();
    }
}
