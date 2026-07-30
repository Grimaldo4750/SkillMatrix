namespace SkillMatrix.Application.Common.Exceptions;

/// <summary>Raised when no record carries the supplied identifier.</summary>
public sealed class NotFoundException : Exception
{
    /// <summary>Creates the exception for a record that was not found.</summary>
    /// <param name="entityType">Name of the entity type that was searched.</param>
    /// <param name="id">Identifier that matched nothing.</param>
    public NotFoundException(string entityType, Guid id)
        : base("error.catalog.notFound")
    {
        EntityType = entityType;
        Id = id;
    }

    /// <summary>Name of the entity type that was searched.</summary>
    public string EntityType { get; }

    /// <summary>Identifier that matched nothing.</summary>
    public Guid Id { get; }
}
