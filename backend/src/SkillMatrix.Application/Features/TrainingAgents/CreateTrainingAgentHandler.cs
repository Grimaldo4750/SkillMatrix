using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Enums;
using SkillMatrix.Domain.Repositories.Competency;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Registers a training agent, internal or external.</summary>
public sealed class CreateTrainingAgentHandler : ICommandHandler<CreateTrainingAgentCommand, TrainingAgentResult>
{
    private readonly ITrainingAgentRepository trainingAgents;

    /// <summary>Creates the handler over the training agent repository.</summary>
    /// <param name="trainingAgents">Data access for whoever delivers training.</param>
    public CreateTrainingAgentHandler(ITrainingAgentRepository trainingAgents) => this.trainingAgents = trainingAgents;

    /// <inheritdoc />
    public ValueTask<TrainingAgentResult> Handle(CreateTrainingAgentCommand command, CancellationToken cancellationToken)
    {
        var kind = TrainingAgentKinds.Parse(command.Kind);

        var trainingAgent = new TrainingAgent
        {
            Kind = kind,
            EmployeeId = command.EmployeeId,
            LegalName = command.LegalName,
            Rfc = kind == TrainingAgentKind.External ? Rfc.CreateForLegalEntity(command.Rfc!) : null,
            StpsRegistrationNumber = command.StpsRegistrationNumber,
            RegistrationValidUntil = command.RegistrationValidUntil,
        };

        trainingAgents.Add(trainingAgent);

        return ValueTask.FromResult(trainingAgent.Adapt<TrainingAgentResult>());
    }
}
