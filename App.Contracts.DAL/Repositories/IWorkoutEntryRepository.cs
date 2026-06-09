using App.Domain;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface IWorkoutEntryRepository : IBaseRepository<WorkoutEntry, Guid>
{
    Task<IEnumerable<WorkoutEntry>> AllAsync(Guid userId);
}
