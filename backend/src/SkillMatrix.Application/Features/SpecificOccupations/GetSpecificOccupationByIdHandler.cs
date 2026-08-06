using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>Reads one official specific occupation by identifier.</summary>
public sealed class GetSpecificOccupationByIdHandler : IQueryHandler<GetSpecificOccupationByIdQuery, SpecificOccupationResult>
{
    private readonly ISpecificOccupationRepository specificOccupations;

    /// <summary>Creates the handler over the specific occupation repository.</summary>
    /// <param name="specificOccupations">Data access for the official specific-occupation catalog.</param>
    public GetSpecificOccupationByIdHandler(ISpecificOccupationRepository specificOccupations) => this.specificOccupations = specificOccupations;

    /// <inheritdoc />
    public async ValueTask<SpecificOccupationResult> Handle(GetSpecificOccupationByIdQuery query, CancellationToken cancellationToken)
    {
        var specificOccupation = await specificOccupations.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SpecificOccupation), query.Id);

        return specificOccupation.Adapt<SpecificOccupationResult>();
    }
}
