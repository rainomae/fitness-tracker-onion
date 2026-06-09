using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class WorkoutEntryRepository : BaseEntityRepository<WorkoutEntry, Guid, AppDbContext>, IWorkoutEntryRepository
{
    public WorkoutEntryRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<WorkoutEntry>> AllAsync(Guid userId)
    {
        return await GetQuery()
            .Where(we => we.DeleteTime == null && we.UserId == userId)
            .Include(we => we.Workout)
            .Include(we => we.WorkoutEntrySets)
                .ThenInclude(s => s.Exercise)
            .ToListAsync();
    }
}
