using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;

namespace App.DAL.EF.Repositories;

public class WorkoutPlanAndGoalRelationRepository : BaseEntityRepository<WorkoutPlanAndGoalRelation, Guid, AppDbContext>, IWorkoutPlanAndGoalRelationRepository
{
    public WorkoutPlanAndGoalRelationRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
