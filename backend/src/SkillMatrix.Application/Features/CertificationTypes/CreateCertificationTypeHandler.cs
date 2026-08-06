using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Creates a certification type, rejecting a code already in use.</summary>
public sealed class CreateCertificationTypeHandler : ICommandHandler<CreateCertificationTypeCommand, CertificationTypeResult>
{
    private readonly ICertificationTypeRepository certificationTypes;

    /// <summary>Creates the handler over the certification type repository.</summary>
    /// <param name="certificationTypes">Data access for kinds of certification.</param>
    public CreateCertificationTypeHandler(ICertificationTypeRepository certificationTypes) =>
        this.certificationTypes = certificationTypes;

    /// <inheritdoc />
    public async ValueTask<CertificationTypeResult> Handle(
        CreateCertificationTypeCommand command,
        CancellationToken cancellationToken)
    {
        if (await certificationTypes.CodeExistsAsync(command.Code, scopeId: null, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.certificationType.code.notUnique");
        }

        var certificationType = new CertificationType
        {
            Code = command.Code,
            Name = command.Name,
            IssuerCategory = IssuerCategories.Parse(command.IssuerCategory),
            ValidityMonths = command.ValidityMonths,
            RequiresDocument = command.RequiresDocument,
        };

        certificationTypes.Add(certificationType);

        return certificationType.Adapt<CertificationTypeResult>();
    }
}
