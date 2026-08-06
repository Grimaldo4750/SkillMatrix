using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Restores a deactivated certification type. A type has no parent, so there is no parent-inactive rule to check.</summary>
public sealed class ActivateCertificationTypeHandler
    : ICommandHandler<ActivateCertificationTypeCommand, CertificationTypeResult>
{
    private readonly ICertificationTypeRepository certificationTypes;

    /// <summary>Creates the handler over the certification type repository.</summary>
    /// <param name="certificationTypes">Data access for kinds of certification.</param>
    public ActivateCertificationTypeHandler(ICertificationTypeRepository certificationTypes) =>
        this.certificationTypes = certificationTypes;

    /// <inheritdoc />
    public async ValueTask<CertificationTypeResult> Handle(
        ActivateCertificationTypeCommand command,
        CancellationToken cancellationToken)
    {
        var certificationType = await certificationTypes.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(CertificationType), command.Id);

        if (certificationType.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        certificationTypes.SetExpectedVersion(certificationType, command.RowVersion);
        certificationType.Activate();
        certificationTypes.Update(certificationType);

        return certificationType.Adapt<CertificationTypeResult>();
    }
}
