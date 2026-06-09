using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;

namespace App.DAL.EF.Repositories;

public class WorkoutPlanAndConfRelationRepository : BaseEntityRepository<WorkoutPlanAndConfRelation, Guid, AppDbContext>, IWorkoutPlanAndConfRelationRepository
{
    public WorkoutPlanAndConfRelationRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
