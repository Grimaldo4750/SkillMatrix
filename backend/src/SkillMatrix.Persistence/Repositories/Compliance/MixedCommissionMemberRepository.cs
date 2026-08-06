using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Persistence.Repositories.Compliance;

/// <summary>Data access for members of a mixed commission.</summary>
public sealed class MixedCommissionMemberRepository
    : CatalogRepositoryBase<MixedCommissionMember>, IMixedCommissionMemberRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public MixedCommissionMemberRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public override Task<bool> CodeExistsAsync(
        string code,
        Guid? scopeId,
        Guid? excludingId,
        CancellationToken cancellationToken) =>
        Task.FromResult(false);

    /// <inheritdoc />
    public Task<bool> HasOverlappingMembershipAsync(
        Guid mixedCommissionId,
        Guid employeeId,
        DateOnly memberFrom,
        DateOnly? memberTo,
        Guid? excludingId,
        CancellationToken cancellationToken)
    {
        var candidateEnd = memberTo ?? DateOnly.MaxValue;

        return Set.AnyAsync(
            member => member.MixedCommissionId == mixedCommissionId
                && member.EmployeeId == employeeId
                && (excludingId == null || member.Id != excludingId)
                && member.MemberFrom <= candidateEnd
                && (member.MemberTo ?? DateOnly.MaxValue) >= memberFrom,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MixedCommissionMember>> GetActiveMembersAsync(
        Guid mixedCommissionId,
        CancellationToken cancellationToken) =>
        await Set.AsNoTracking()
            .Where(member => member.MixedCommissionId == mixedCommissionId && member.IsActive)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<MixedCommissionMember> ApplyParentFilter(
        IQueryable<MixedCommissionMember> query,
        Guid? parentId) =>
        parentId is { } commissionId ? query.Where(member => member.MixedCommissionId == commissionId) : query;
}
