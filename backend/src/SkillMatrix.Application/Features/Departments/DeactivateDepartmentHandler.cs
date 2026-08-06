using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>
/// Deactivates a department, rejecting the request when it is already inactive or when active
/// production lines or job positions still reference it.
/// </summary>
public sealed class DeactivateDepartmentHandler : ICommandHandler<DeactivateDepartmentCommand, DepartmentResult>
{
    private readonly IDepartmentRepository departments;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the department repository and the dependency guard.</summary>
    /// <param name="departments">Data access for departments.</param>
    /// <param name="dependencyGuard">Resolves what actively references the department.</param>
    public DeactivateDepartmentHandler(IDepartmentRepository departments, IDependencyGuard dependencyGuard)
    {
        this.departments = departments;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<DepartmentResult> Handle(
        DeactivateDepartmentCommand command,
        CancellationToken cancellationToken)
    {
        var department = await departments.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Department), command.Id);

        if (!department.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<Department>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        departments.SetExpectedVersion(department, command.RowVersion);
        department.Deactivate();
        departments.Update(department);

        return department.Adapt<DepartmentResult>();
    }
}
