using App.Domain;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface IWorkoutEntrySetRepository : IBaseRepository<WorkoutEntrySet, Guid>
{
}
