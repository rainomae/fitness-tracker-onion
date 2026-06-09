using System.ComponentModel.DataAnnotations;
using App.DTO.v1;

namespace WebApp.ViewModels;

public class LogMealViewModel
{
    public Guid? EntryId { get; set; }

    public Guid? MealId { get; set; }

    public string? CustomMealName { get; set; }
    public List<LogMealIngredientViewModel> Ingredients { get; set; } = new();

    [Required]
    public DateTime MealEntryDate { get; set; } = DateTime.Today;

    public List<MealDto> AvailableMeals { get; set; } = new();

    public List<RecentMealItemDto> RecentMeals { get; set; } = new();
}

public class LogMealIngredientViewModel
{
    public Guid IngredientId { get; set; }
    public decimal Amount { get; set; } = 100;
}
