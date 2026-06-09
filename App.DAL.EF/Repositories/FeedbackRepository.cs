using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class FeedbackRepository : BaseEntityRepository<Feedback, Guid, AppDbContext>, IFeedbackRepository
{
    public FeedbackRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<Feedback>> AllForUserAsync(Guid userId)
    {
        return await GetQuery()
            .Where(f => f.DeleteTime == null && f.UserId == userId)
            .Include(f => f.Coach)
            .OrderByDescending(f => f.FeedbackTime)
            .ToListAsync();
    }
}
