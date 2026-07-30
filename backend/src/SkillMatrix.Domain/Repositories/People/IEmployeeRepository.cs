using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Domain.Repositories.People;

/// <summary>Data access for the workforce master.</summary>
public interface IEmployeeRepository : ICatalogRepository<Employee>
{
    /// <summary>Indicates whether a population registry code is already recorded.</summary>
    /// <param name="curp">The code to test.</param>
    /// <param name="excludingId">Identifier to ignore, so an update does not collide with itself.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns><see langword="true"/> when the code is already recorded.</returns>
    Task<bool> CurpExistsAsync(Curp curp, Guid? excludingId, CancellationToken cancellationToken);

    /// <summary>Indicates whether a payroll number is already used at a work centre.</summary>
    /// <param name="employeeNumber">The number to test.</param>
    /// <param name="plantId">Identifier of the work centre that bounds uniqueness.</param>
    /// <param name="excludingId">Identifier to ignore, so an update does not collide with itself.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns><see langword="true"/> when the number is already used at that work centre.</returns>
    Task<bool> EmployeeNumberExistsAsync(
        string employeeNumber,
        Guid plantId,
        Guid? excludingId,
        CancellationToken cancellationToken);

    /// <summary>Counts the active workers currently assigned to a work centre.</summary>
    /// <param name="plantId">Identifier of the work centre.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>How many active workers the work centre has.</returns>
    Task<int> CountActiveByPlantAsync(Guid plantId, CancellationToken cancellationToken);
}
