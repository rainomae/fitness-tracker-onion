using App.DTO.v1;

namespace App.Contracts.BLL.Services;

public interface IGoalService
{
    Task<IEnumerable<GoalDto>> GetAllForUserAsync(Guid userId);
    Task<GoalSummaryDto> GetSummaryForUserAsync(Guid userId);
    Task<GoalDto?> GetByIdAsync(Guid id, Guid userId);
    Task<GoalDto> CreateAsync(GoalDto dto, Guid userId);
    Task<GoalDto> UpdateAsync(GoalDto dto, Guid userId);
    Task<GoalDto?> UpdateProgressAsync(Guid id, decimal currentAmount, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
}
