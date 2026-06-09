using App.Domain;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface IWorkoutPlanRepository : IBaseRepository<WorkoutPlan, Guid>
{
    Task<IEnumerable<WorkoutPlan>> AllAsync(Guid userId);
}
