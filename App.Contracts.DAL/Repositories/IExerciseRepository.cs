using App.Domain;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface IExerciseRepository : IBaseRepository<Exercise, Guid>
{
    /// <summary>
    /// Returns public exercises (no userId) or exercises filtered by userId if provided.
    /// </summary>
    Task<IEnumerable<Exercise>> AllAsync(string? userId = null);
}
