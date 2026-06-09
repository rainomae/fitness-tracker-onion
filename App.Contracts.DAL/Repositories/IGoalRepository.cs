using App.Domain;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface IGoalRepository : IBaseRepository<Goal, Guid>
{
    Task<IEnumerable<Goal>> AllAsync(Guid userId);
}
