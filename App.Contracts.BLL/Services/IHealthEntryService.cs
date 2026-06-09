using App.DTO.v1;

namespace App.Contracts.BLL.Services;

public interface IHealthEntryService
{
    Task<IEnumerable<HealthEntryDto>> GetAllForUserAsync(Guid userId);
    Task<IEnumerable<HealthEntryDto>> GetFilteredForUserAsync(Guid userId, string? search, DateTime? dateFrom, DateTime? dateTo);
    Task<HealthSummaryDto> GetSummaryForUserAsync(Guid userId);
    Task<HealthEntryDto?> GetByIdAsync(Guid id, Guid userId);
    Task<HealthEntryDto> CreateAsync(HealthEntryDto dto, Guid userId);
    Task<HealthEntryDto> UpdateAsync(HealthEntryDto dto, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
}
