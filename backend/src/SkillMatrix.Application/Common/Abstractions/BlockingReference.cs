namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>How many active records of one type stand in the way of deactivating another.</summary>
/// <param name="EntityType">Name of the referring entity type.</param>
/// <param name="Count">How many active records of that type refer to the target.</param>
public sealed record BlockingReference(string EntityType, int Count);
