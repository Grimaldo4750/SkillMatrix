using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>Reads one skill by identifier.</summary>
public sealed class GetSkillByIdHandler : IQueryHandler<GetSkillByIdQuery, SkillResult>
{
    private readonly ISkillRepository skills;

    /// <summary>Creates the handler over the skill repository.</summary>
    /// <param name="skills">Data access for skills.</param>
    public GetSkillByIdHandler(ISkillRepository skills) => this.skills = skills;

    /// <inheritdoc />
    public async ValueTask<SkillResult> Handle(GetSkillByIdQuery query, CancellationToken cancellationToken)
    {
        var skill = await skills.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Skill), query.Id);

        return skill.Adapt<SkillResult>();
    }
}
