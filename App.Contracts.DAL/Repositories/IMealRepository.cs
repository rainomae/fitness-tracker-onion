using App.Domain;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface IMealRepository : IBaseRepository<Meal, Guid>
{
    Task<IEnumerable<Meal>> AllAsync(Guid userId);
}
