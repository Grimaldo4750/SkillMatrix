using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>
/// Deactivates a certification type, rejecting the request when it is already inactive or when
/// active records still reference it.
/// </summary>
public sealed class DeactivateCertificationTypeHandler
    : ICommandHandler<DeactivateCertificationTypeCommand, CertificationTypeResult>
{
    private readonly ICertificationTypeRepository certificationTypes;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the certification type repository and the dependency guard.</summary>
    /// <param name="certificationTypes">Data access for kinds of certification.</param>
    /// <param name="dependencyGuard">Resolves what actively references the type.</param>
    public DeactivateCertificationTypeHandler(
        ICertificationTypeRepository certificationTypes,
        IDependencyGuard dependencyGuard)
    {
        this.certificationTypes = certificationTypes;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<CertificationTypeResult> Handle(
        DeactivateCertificationTypeCommand command,
        CancellationToken cancellationToken)
    {
        var certificationType = await certificationTypes.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(CertificationType), command.Id);

        if (!certificationType.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<CertificationType>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        certificationTypes.SetExpectedVersion(certificationType, command.RowVersion);
        certificationType.Deactivate();
        certificationTypes.Update(certificationType);

        return certificationType.Adapt<CertificationTypeResult>();
    }
}
