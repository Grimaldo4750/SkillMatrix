using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Replaces the writable fields of a job position level, rejecting a code or ordinal already in use.</summary>
public sealed class UpdateJobPositionLevelHandler : ICommandHandler<UpdateJobPositionLevelCommand, JobPositionLevelResult>
{
    private readonly IJobPositionLevelRepository levels;

    /// <summary>Creates the handler over the job position level repository.</summary>
    /// <param name="levels">Data access for job position levels.</param>
    public UpdateJobPositionLevelHandler(IJobPositionLevelRepository levels) => this.levels = levels;

    /// <inheritdoc />
    public async ValueTask<JobPositionLevelResult> Handle(
        UpdateJobPositionLevelCommand command,
        CancellationToken cancellationToken)
    {
        var level = await levels.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPositionLevel), command.Id);

        if (await levels.CodeExistsAsync(command.Code, command.JobPositionId, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.jobPositionLevel.code.notUnique");
        }

        if (await levels.OrdinalExistsAsync(command.Ordinal, command.JobPositionId, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.jobPositionLevel.ordinal.notUnique");
        }

        levels.SetExpectedVersion(level, command.RowVersion);

        level.JobPositionId = command.JobPositionId;
        level.Code = command.Code;
        level.Name = command.Name;
        level.Ordinal = command.Ordinal;

        levels.Update(level);

        return level.Adapt<JobPositionLevelResult>();
    }
}
