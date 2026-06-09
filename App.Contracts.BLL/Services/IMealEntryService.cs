using App.DTO.v1;

namespace App.Contracts.BLL.Services;

public interface IMealEntryService
{
    Task<IEnumerable<MealEntryDto>> GetAllForUserAsync(Guid userId);
    Task<MealEntryDto?> GetByIdAsync(Guid id, Guid userId);
    Task<MealEntryDto> CreateAsync(MealEntryDto dto, Guid userId);
    Task<MealEntryDto> UpdateAsync(MealEntryDto dto, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
    Task<NutritionTotalsDto> GetNutritionForDateAsync(Guid userId, DateTime date);
    Task<IEnumerable<MealEntryWithMacrosDto>> GetEntriesWithMacrosForUserAsync(Guid userId, bool todayOnly, string? search, DateTime? dateFrom, DateTime? dateTo);
    Task<IEnumerable<RecentMealItemDto>> GetRecentMealItemsForUserAsync(Guid userId, int count);
    Task<MealEntryDto?> LogExistingMealAsync(Guid userId, Guid mealId, DateTime mealEntryDate);
    Task<MealEntryDto> LogCustomMealAsync(Guid userId, string mealName, List<(Guid IngredientId, decimal Amount)> ingredients, DateTime mealEntryDate);
    Task<bool> UpdateEntryWithExistingMealAsync(Guid userId, Guid entryId, Guid mealId, DateTime mealEntryDate);
    Task<bool> UpdateEntryWithCustomMealAsync(Guid userId, Guid entryId, string? customMealName, List<(Guid IngredientId, decimal Amount)> ingredients, DateTime mealEntryDate);
    Task<MealEntryEditDataDto?> GetEntryEditDataAsync(Guid entryId, Guid userId);
}
