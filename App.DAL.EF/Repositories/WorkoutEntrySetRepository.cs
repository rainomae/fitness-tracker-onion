using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;

namespace App.DAL.EF.Repositories;

public class WorkoutEntrySetRepository : BaseEntityRepository<WorkoutEntrySet, Guid, AppDbContext>, IWorkoutEntrySetRepository
{
    public WorkoutEntrySetRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
