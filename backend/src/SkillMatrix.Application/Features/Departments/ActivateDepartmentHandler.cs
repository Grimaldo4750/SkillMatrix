using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Restores a deactivated department, rejecting the request when its area is inactive.</summary>
public sealed class ActivateDepartmentHandler : ICommandHandler<ActivateDepartmentCommand, DepartmentResult>
{
    private readonly IDepartmentRepository departments;
    private readonly IAreaRepository areas;

    /// <summary>Creates the handler over the department and area repositories.</summary>
    /// <param name="departments">Data access for departments.</param>
    /// <param name="areas">Data access for areas, used to check the parent's state.</param>
    public ActivateDepartmentHandler(IDepartmentRepository departments, IAreaRepository areas)
    {
        this.departments = departments;
        this.areas = areas;
    }

    /// <inheritdoc />
    public async ValueTask<DepartmentResult> Handle(ActivateDepartmentCommand command, CancellationToken cancellationToken)
    {
        var department = await departments.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Department), command.Id);

        if (department.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        var area = await areas.GetByIdAsync(department.AreaId, cancellationToken);

        if (area is null || !area.IsActive)
        {
            throw new BusinessRuleViolationException("error.catalog.parentIsInactive");
        }

        departments.SetExpectedVersion(department, command.RowVersion);
        department.Activate();
        departments.Update(department);

        return department.Adapt<DepartmentResult>();
    }
}
