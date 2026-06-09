using App.Domain;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface IMealEntryRepository : IBaseRepository<MealEntry, Guid>
{
    Task<IEnumerable<MealEntry>> AllAsync(Guid userId);
}
