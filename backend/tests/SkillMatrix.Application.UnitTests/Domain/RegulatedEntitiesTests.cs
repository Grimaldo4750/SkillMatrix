using Shouldly;
using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Organization;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Domain;

/// <summary>
/// Covers the registry that decides whether a hard delete may ever be exposed for an entity
/// type. Plant is regulated — it is the legal work centre named on every constancia it
/// issues — so it must never allow a hard delete, which is why no delete handler exists for it.
/// </summary>
public sealed class RegulatedEntitiesTests
{
    [Fact]
    public void Plant_is_regulated()
    {
        RegulatedEntities.IsRegulated(typeof(Plant)).ShouldBeTrue();
    }

    [Fact]
    public void Plant_does_not_allow_hard_delete()
    {
        RegulatedEntities.AllowsHardDelete(typeof(Plant)).ShouldBeFalse();
    }

    [Fact]
    public void Area_allows_hard_delete_because_it_is_not_regulated()
    {
        RegulatedEntities.IsRegulated(typeof(Area)).ShouldBeFalse();
        RegulatedEntities.AllowsHardDelete(typeof(Area)).ShouldBeTrue();
    }
}
