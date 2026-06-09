using App.DTO.v1;

namespace WebApp.ViewModels;

public class NutritionIndexViewModel
{
    public decimal TodayCalories { get; set; }
    public decimal TodayProtein { get; set; }
    public decimal TodayFat { get; set; }
    public decimal TodayCarbs { get; set; }
    public int? DailyCalorieTarget { get; set; }
    public int? DailyProteinTarget { get; set; }

    public MealPlanDto? ActiveMealPlan { get; set; }
    public List<MealPlanWithMacroMealsDto> MealPlansWithMeals { get; set; } = new();
    public List<MealEntryWithMacrosDto> TodayMeals { get; set; } = new();
    public List<MealEntryWithMacrosDto> RecentMealEntries { get; set; } = new();
    public List<IngredientLibraryDto> Ingredients { get; set; } = new();
    public string? ActiveTab { get; set; } = "plan";

    public string? Search { get; set; }
    public string? DateFrom { get; set; }
    public string? DateTo { get; set; }
}
