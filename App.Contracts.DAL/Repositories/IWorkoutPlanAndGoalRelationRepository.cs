using App.Domain;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface IWorkoutPlanAndGoalRelationRepository : IBaseRepository<WorkoutPlanAndGoalRelation, Guid>
{
}
