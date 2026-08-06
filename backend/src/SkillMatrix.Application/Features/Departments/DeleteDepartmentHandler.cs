using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Removes a department, rejecting the request when any record still references it.</summary>
public sealed class DeleteDepartmentHandler : ICommandHandler<DeleteDepartmentCommand, Unit>
{
    private readonly IDepartmentRepository departments;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the department repository and the dependency guard.</summary>
    /// <param name="departments">Data access for departments.</param>
    /// <param name="dependencyGuard">Resolves what actively references the department.</param>
    public DeleteDepartmentHandler(IDepartmentRepository departments, IDependencyGuard dependencyGuard)
    {
        this.departments = departments;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<Unit> Handle(DeleteDepartmentCommand command, CancellationToken cancellationToken)
    {
        var department = await departments.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Department), command.Id);

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<Department>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        departments.SetExpectedVersion(department, command.RowVersion);
        departments.Remove(department);

        return Unit.Value;
    }
}
