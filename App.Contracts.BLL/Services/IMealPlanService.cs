using App.DTO.v1;

namespace App.Contracts.BLL.Services;

public interface IMealPlanService
{
    Task<IEnumerable<MealPlanDto>> GetAllForUserAsync(Guid userId);
    Task<MealPlanDto?> GetByIdAsync(Guid id, Guid userId);
    Task<MealPlanDto> CreateAsync(MealPlanDto dto, Guid userId);
    Task<MealPlanDto> UpdateAsync(MealPlanDto dto, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
    Task<MealPlanDto?> GetActiveForUserAsync(Guid userId);
    Task<IEnumerable<MealPlanWithMacroMealsDto>> GetPlansWithCoachMealsForUserAsync(Guid userId);
    Task<IEnumerable<MealPlanDto>> GetForCoachAndTraineeAsync(Guid coachId, Guid traineeId);
    Task<Guid?> CreateForTraineeAsync(Guid coachId, CreateMealPlanRequestDto request);
    Task<MealPlanWithMealsDto?> GetPlanForCoachAsync(Guid planId, Guid coachId);
    Task<bool> UpdateForCoachAsync(Guid coachId, Guid planId, CreateMealPlanRequestDto request);
    Task<bool> DeleteForCoachAsync(Guid planId, Guid coachId);
}
