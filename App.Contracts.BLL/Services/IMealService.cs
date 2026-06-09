using App.DTO.v1;

namespace App.Contracts.BLL.Services;

public interface IMealService
{
    Task<IEnumerable<MealDto>> GetAllForUserAsync(Guid userId);
    Task<MealDto?> GetByIdAsync(Guid id, Guid userId);
    Task<MealDto> CreateAsync(MealDto dto, Guid userId);
    Task<MealDto> UpdateAsync(MealDto dto, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
}
