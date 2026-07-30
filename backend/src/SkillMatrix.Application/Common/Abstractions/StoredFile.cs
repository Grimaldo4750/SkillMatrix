namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>What the storage reports back once content has been written.</summary>
/// <param name="StorageKey">Opaque key used to retrieve the content later.</param>
/// <param name="Sha256Hash">Hash of the content, used for integrity and duplicate detection.</param>
/// <param name="SizeBytes">How many bytes were written.</param>
public sealed record StoredFile(string StorageKey, string Sha256Hash, long SizeBytes);
