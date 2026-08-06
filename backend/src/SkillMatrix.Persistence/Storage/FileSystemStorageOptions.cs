namespace SkillMatrix.Persistence.Storage;

/// <summary>Configuration for <see cref="FileSystemFileStorage" />.</summary>
public sealed class FileSystemStorageOptions
{
    /// <summary>Name of the configuration section this type binds to.</summary>
    public const string SectionName = "FileStorage";

    /// <summary>
    /// Root directory, local or a UNC share, that evidence binaries are written under. Required;
    /// the storage refuses to operate without it.
    /// </summary>
    public required string RootPath { get; set; }
}
