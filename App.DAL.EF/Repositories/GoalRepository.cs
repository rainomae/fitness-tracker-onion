using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class GoalRepository : BaseEntityRepository<Goal, Guid, AppDbContext>, IGoalRepository
{
    public GoalRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<Goal>> AllAsync(Guid userId)
    {
        return await GetQuery()
            .Where(g => g.DeleteTime == null && g.UserId == userId)
            .ToListAsync();
    }
}
