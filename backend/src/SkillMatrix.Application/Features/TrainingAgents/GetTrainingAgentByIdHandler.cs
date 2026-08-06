using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Reads one training agent by identifier.</summary>
public sealed class GetTrainingAgentByIdHandler : IQueryHandler<GetTrainingAgentByIdQuery, TrainingAgentResult>
{
    private readonly ITrainingAgentRepository trainingAgents;

    /// <summary>Creates the handler over the training agent repository.</summary>
    /// <param name="trainingAgents">Data access for whoever delivers training.</param>
    public GetTrainingAgentByIdHandler(ITrainingAgentRepository trainingAgents) => this.trainingAgents = trainingAgents;

    /// <inheritdoc />
    public async ValueTask<TrainingAgentResult> Handle(
        GetTrainingAgentByIdQuery query,
        CancellationToken cancellationToken)
    {
        var trainingAgent = await trainingAgents.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(TrainingAgent), query.Id);

        return trainingAgent.Adapt<TrainingAgentResult>();
    }
}
