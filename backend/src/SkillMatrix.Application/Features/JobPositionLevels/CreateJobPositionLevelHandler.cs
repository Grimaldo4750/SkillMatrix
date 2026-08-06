using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>
/// Adds a level to a job position, rejecting a code or an ordinal already in use within it.
/// </summary>
public sealed class CreateJobPositionLevelHandler : ICommandHandler<CreateJobPositionLevelCommand, JobPositionLevelResult>
{
    private readonly IJobPositionLevelRepository levels;

    /// <summary>Creates the handler over the job position level repository.</summary>
    /// <param name="levels">Data access for job position levels.</param>
    public CreateJobPositionLevelHandler(IJobPositionLevelRepository levels) => this.levels = levels;

    /// <inheritdoc />
    public async ValueTask<JobPositionLevelResult> Handle(
        CreateJobPositionLevelCommand command,
        CancellationToken cancellationToken)
    {
        if (await levels.CodeExistsAsync(command.Code, command.JobPositionId, null, cancellationToken))
        {
            throw new ConflictException("validation.jobPositionLevel.code.notUnique");
        }

        if (await levels.OrdinalExistsAsync(command.Ordinal, command.JobPositionId, null, cancellationToken))
        {
            throw new ConflictException("validation.jobPositionLevel.ordinal.notUnique");
        }

        var level = new JobPositionLevel
        {
            JobPositionId = command.JobPositionId,
            Code = command.Code,
            Name = command.Name,
            Ordinal = command.Ordinal,
        };

        levels.Add(level);

        return level.Adapt<JobPositionLevelResult>();
    }
}
