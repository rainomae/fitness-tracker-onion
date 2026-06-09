using Base.Domain;
using App.Domain.Identity;

namespace App.Domain;

public class Meal : BaseEntity
{
    public LangStr MealName { get; set; } = new LangStr();
    public LangStr? MealDesc { get; set; }
    public string? MealNutritionDesc { get; set; }

    public Guid? CoachId { get; set; }
    public AppUser? Coach { get; set; }

    public Guid UserId { get; set; }
    public AppUser? User { get; set; }

    public DateTime? DeleteTime { get; set; }

    // Navigation
    public ICollection<IngredientInMeal>? IngredientsInMeal { get; set; }
    public ICollection<MealEntry>? MealEntries { get; set; }
}
