using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Reads one shift by identifier.</summary>
public sealed class GetShiftByIdHandler : IQueryHandler<GetShiftByIdQuery, ShiftResult>
{
    private readonly IShiftRepository shifts;

    /// <summary>Creates the handler over the shift repository.</summary>
    /// <param name="shifts">Data access for shifts.</param>
    public GetShiftByIdHandler(IShiftRepository shifts) => this.shifts = shifts;

    /// <inheritdoc />
    public async ValueTask<ShiftResult> Handle(GetShiftByIdQuery query, CancellationToken cancellationToken)
    {
        var shift = await shifts.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Shift), query.Id);

        return shift.Adapt<ShiftResult>();
    }
}
