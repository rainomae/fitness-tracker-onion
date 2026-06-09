using App.Domain;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface IWorkoutRepository : IBaseRepository<Workout, Guid>
{
    Task<IEnumerable<Workout>> AllAsync(Guid userId);
    Task<Workout?> FindWithDetailsAsync(Guid id);
}
