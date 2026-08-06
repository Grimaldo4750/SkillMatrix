using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Enums;
using SkillMatrix.Domain.Repositories.Competency;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Replaces the writable fields of a training agent.</summary>
public sealed class UpdateTrainingAgentHandler : ICommandHandler<UpdateTrainingAgentCommand, TrainingAgentResult>
{
    private readonly ITrainingAgentRepository trainingAgents;

    /// <summary>Creates the handler over the training agent repository.</summary>
    /// <param name="trainingAgents">Data access for whoever delivers training.</param>
    public UpdateTrainingAgentHandler(ITrainingAgentRepository trainingAgents) => this.trainingAgents = trainingAgents;

    /// <inheritdoc />
    public async ValueTask<TrainingAgentResult> Handle(
        UpdateTrainingAgentCommand command,
        CancellationToken cancellationToken)
    {
        var trainingAgent = await trainingAgents.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(TrainingAgent), command.Id);

        var kind = TrainingAgentKinds.Parse(command.Kind);

        trainingAgents.SetExpectedVersion(trainingAgent, command.RowVersion);

        trainingAgent.Kind = kind;
        trainingAgent.EmployeeId = command.EmployeeId;
        trainingAgent.LegalName = command.LegalName;
        trainingAgent.Rfc = kind == TrainingAgentKind.External ? Rfc.CreateForLegalEntity(command.Rfc!) : null;
        trainingAgent.StpsRegistrationNumber = command.StpsRegistrationNumber;
        trainingAgent.RegistrationValidUntil = command.RegistrationValidUntil;

        trainingAgents.Update(trainingAgent);

        return trainingAgent.Adapt<TrainingAgentResult>();
    }
}
