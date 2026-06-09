using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class WorkoutRepository : BaseEntityRepository<Workout, Guid, AppDbContext>, IWorkoutRepository
{
    public WorkoutRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<Workout>> AllAsync(Guid userId)
    {
        return await GetQuery()
            .Where(w => w.DeleteTime == null && w.UserId == userId)
            .Include(w => w.ExercisesInWorkout)
            .ToListAsync();
    }

    public async Task<Workout?> FindWithDetailsAsync(Guid id)
    {
        return await GetQuery()
            .Where(w => w.DeleteTime == null && w.Id == id)
            .Include(w => w.ExercisesInWorkout)
                .ThenInclude(e => e.Exercise)
            .FirstOrDefaultAsync();
    }
}
