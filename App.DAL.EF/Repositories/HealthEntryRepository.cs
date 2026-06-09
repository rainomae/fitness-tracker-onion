using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class HealthEntryRepository : BaseEntityRepository<HealthEntry, Guid, AppDbContext>, IHealthEntryRepository
{
    public HealthEntryRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<HealthEntry>> AllAsync(Guid userId)
    {
        return await GetQuery()
            .Where(he => he.DeleteTime == null && he.UserId == userId)
            .OrderByDescending(he => he.Since)
            .ToListAsync();
    }

    public async Task<IEnumerable<HealthEntry>> GetFilteredForUserAsync(Guid userId, string? search, DateTime? dateFrom, DateTime? dateTo)
    {
        var query = GetQuery().Where(h => h.DeleteTime == null && h.UserId == userId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            query = query.Where(h => h.FeelingOrGoal != null && h.FeelingOrGoal.ToLower().Contains(s));
        }

        if (dateFrom.HasValue) query = query.Where(h => h.Since >= dateFrom.Value);
        if (dateTo.HasValue) query = query.Where(h => h.Since <= dateTo.Value);

        return await query.OrderByDescending(h => h.Since).ToListAsync();
    }
}
