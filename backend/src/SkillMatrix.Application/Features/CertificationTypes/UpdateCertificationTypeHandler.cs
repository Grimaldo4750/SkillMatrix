using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Replaces the writable fields of a certification type, rejecting a code already in use.</summary>
public sealed class UpdateCertificationTypeHandler : ICommandHandler<UpdateCertificationTypeCommand, CertificationTypeResult>
{
    private readonly ICertificationTypeRepository certificationTypes;

    /// <summary>Creates the handler over the certification type repository.</summary>
    /// <param name="certificationTypes">Data access for kinds of certification.</param>
    public UpdateCertificationTypeHandler(ICertificationTypeRepository certificationTypes) =>
        this.certificationTypes = certificationTypes;

    /// <inheritdoc />
    public async ValueTask<CertificationTypeResult> Handle(
        UpdateCertificationTypeCommand command,
        CancellationToken cancellationToken)
    {
        var certificationType = await certificationTypes.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(CertificationType), command.Id);

        if (await certificationTypes.CodeExistsAsync(command.Code, scopeId: null, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.certificationType.code.notUnique");
        }

        certificationTypes.SetExpectedVersion(certificationType, command.RowVersion);

        certificationType.Code = command.Code;
        certificationType.Name = command.Name;
        certificationType.IssuerCategory = IssuerCategories.Parse(command.IssuerCategory);
        certificationType.ValidityMonths = command.ValidityMonths;
        certificationType.RequiresDocument = command.RequiresDocument;

        certificationTypes.Update(certificationType);

        return certificationType.Adapt<CertificationTypeResult>();
    }
}
