using App.Domain;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface IMealPlanRepository : IBaseRepository<MealPlan, Guid>
{
    Task<IEnumerable<MealPlan>> AllAsync(Guid userId);
}
