using App.Domain;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface IHealthEntryRepository : IBaseRepository<HealthEntry, Guid>
{
    Task<IEnumerable<HealthEntry>> AllAsync(Guid userId);
    Task<IEnumerable<HealthEntry>> GetFilteredForUserAsync(Guid userId, string? search, DateTime? dateFrom, DateTime? dateTo);
}
