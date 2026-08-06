using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Removes a certification type, rejecting the request when any record still references it.</summary>
public sealed class DeleteCertificationTypeHandler : ICommandHandler<DeleteCertificationTypeCommand, Unit>
{
    private readonly ICertificationTypeRepository certificationTypes;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the certification type repository and the dependency guard.</summary>
    /// <param name="certificationTypes">Data access for kinds of certification.</param>
    /// <param name="dependencyGuard">Resolves what actively references the type.</param>
    public DeleteCertificationTypeHandler(
        ICertificationTypeRepository certificationTypes,
        IDependencyGuard dependencyGuard)
    {
        this.certificationTypes = certificationTypes;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<Unit> Handle(DeleteCertificationTypeCommand command, CancellationToken cancellationToken)
    {
        var certificationType = await certificationTypes.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(CertificationType), command.Id);

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<CertificationType>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        certificationTypes.SetExpectedVersion(certificationType, command.RowVersion);
        certificationTypes.Remove(certificationType);

        return Unit.Value;
    }
}
