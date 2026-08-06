using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Removes a job position requirement.</summary>
public sealed class DeleteJobPositionRequirementHandler : ICommandHandler<DeleteJobPositionRequirementCommand, Unit>
{
    private readonly IJobPositionRequirementRepository requirements;

    /// <summary>Creates the handler over the job position requirement repository.</summary>
    /// <param name="requirements">Data access for the requirement profile of a job position level.</param>
    public DeleteJobPositionRequirementHandler(IJobPositionRequirementRepository requirements) =>
        this.requirements = requirements;

    /// <inheritdoc />
    public async ValueTask<Unit> Handle(DeleteJobPositionRequirementCommand command, CancellationToken cancellationToken)
    {
        var requirement = await requirements.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPositionRequirement), command.Id);

        requirements.SetExpectedVersion(requirement, command.RowVersion);
        requirements.Remove(requirement);

        return Unit.Value;
    }
}
