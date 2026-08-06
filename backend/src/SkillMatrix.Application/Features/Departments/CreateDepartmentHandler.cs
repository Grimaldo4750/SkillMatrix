using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Creates a department, rejecting a code already in use within the area.</summary>
public sealed class CreateDepartmentHandler : ICommandHandler<CreateDepartmentCommand, DepartmentResult>
{
    private readonly IDepartmentRepository departments;

    /// <summary>Creates the handler over the department repository.</summary>
    /// <param name="departments">Data access for departments.</param>
    public CreateDepartmentHandler(IDepartmentRepository departments) => this.departments = departments;

    /// <inheritdoc />
    public async ValueTask<DepartmentResult> Handle(CreateDepartmentCommand command, CancellationToken cancellationToken)
    {
        if (await departments.CodeExistsAsync(command.Code, command.AreaId, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.department.code.notUnique");
        }

        var department = new Department
        {
            AreaId = command.AreaId,
            Code = command.Code,
            Name = command.Name,
            Description = command.Description,
        };

        departments.Add(department);

        return department.Adapt<DepartmentResult>();
    }
}
