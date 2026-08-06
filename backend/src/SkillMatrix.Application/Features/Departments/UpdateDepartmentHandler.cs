using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Replaces the writable fields of a department, rejecting a code already in use.</summary>
public sealed class UpdateDepartmentHandler : ICommandHandler<UpdateDepartmentCommand, DepartmentResult>
{
    private readonly IDepartmentRepository departments;

    /// <summary>Creates the handler over the department repository.</summary>
    /// <param name="departments">Data access for departments.</param>
    public UpdateDepartmentHandler(IDepartmentRepository departments) => this.departments = departments;

    /// <inheritdoc />
    public async ValueTask<DepartmentResult> Handle(UpdateDepartmentCommand command, CancellationToken cancellationToken)
    {
        var department = await departments.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Department), command.Id);

        if (await departments.CodeExistsAsync(command.Code, command.AreaId, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.department.code.notUnique");
        }

        departments.SetExpectedVersion(department, command.RowVersion);

        department.AreaId = command.AreaId;
        department.Code = command.Code;
        department.Name = command.Name;
        department.Description = command.Description;

        departments.Update(department);

        return department.Adapt<DepartmentResult>();
    }
}
