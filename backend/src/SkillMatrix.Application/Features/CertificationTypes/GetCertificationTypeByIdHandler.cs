using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Reads one certification type by identifier.</summary>
public sealed class GetCertificationTypeByIdHandler : IQueryHandler<GetCertificationTypeByIdQuery, CertificationTypeResult>
{
    private readonly ICertificationTypeRepository certificationTypes;

    /// <summary>Creates the handler over the certification type repository.</summary>
    /// <param name="certificationTypes">Data access for kinds of certification.</param>
    public GetCertificationTypeByIdHandler(ICertificationTypeRepository certificationTypes) =>
        this.certificationTypes = certificationTypes;

    /// <inheritdoc />
    public async ValueTask<CertificationTypeResult> Handle(
        GetCertificationTypeByIdQuery query,
        CancellationToken cancellationToken)
    {
        var certificationType = await certificationTypes.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(CertificationType), query.Id);

        return certificationType.Adapt<CertificationTypeResult>();
    }
}
