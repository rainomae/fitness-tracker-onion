using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class WorkoutPlanRepository : BaseEntityRepository<WorkoutPlan, Guid, AppDbContext>, IWorkoutPlanRepository
{
    public WorkoutPlanRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<WorkoutPlan>> AllAsync(Guid userId)
    {
        return await GetQuery()
            .Where(wp => wp.DeleteTime == null && wp.UserId == userId)
            .ToListAsync();
    }
}
