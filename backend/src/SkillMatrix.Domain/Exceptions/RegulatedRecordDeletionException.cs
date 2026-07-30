namespace SkillMatrix.Domain.Exceptions;

/// <summary>
/// Raised when a hard delete is attempted against a regulated record. Regulated records are
/// never removed, whether or not other records reference them, because their absence cannot be
/// distinguished from an omission during an inspection.
/// </summary>
public sealed class RegulatedRecordDeletionException : Exception
{
    /// <summary>Creates the exception for the entity type whose deletion was refused.</summary>
    /// <param name="entityType">The name of the regulated entity type.</param>
    public RegulatedRecordDeletionException(string entityType)
        : base("error.catalog.regulatedRecordCannotBeHardDeleted") => EntityType = entityType;

    /// <summary>The name of the entity type whose deletion was refused.</summary>
    public string EntityType { get; }
}
