using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class MealPlanRepository : BaseEntityRepository<MealPlan, Guid, AppDbContext>, IMealPlanRepository
{
    public MealPlanRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<MealPlan>> AllAsync(Guid userId)
    {
        return await GetQuery()
            .Where(mp => mp.DeleteTime == null && mp.UserId == userId)
            .ToListAsync();
    }
}
