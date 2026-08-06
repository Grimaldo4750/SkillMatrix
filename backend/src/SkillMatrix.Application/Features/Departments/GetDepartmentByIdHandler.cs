using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Reads one department by identifier.</summary>
public sealed class GetDepartmentByIdHandler : IQueryHandler<GetDepartmentByIdQuery, DepartmentResult>
{
    private readonly IDepartmentRepository departments;

    /// <summary>Creates the handler over the department repository.</summary>
    /// <param name="departments">Data access for departments.</param>
    public GetDepartmentByIdHandler(IDepartmentRepository departments) => this.departments = departments;

    /// <inheritdoc />
    public async ValueTask<DepartmentResult> Handle(GetDepartmentByIdQuery query, CancellationToken cancellationToken)
    {
        var department = await departments.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Department), query.Id);

        return department.Adapt<DepartmentResult>();
    }
}
