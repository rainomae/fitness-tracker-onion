using Base.Domain;

namespace App.Domain;

public class IngredientInMeal : BaseEntity
{
    public Guid MealId { get; set; }
    public Meal? Meal { get; set; }

    public Guid IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }

    public decimal Amount { get; set; } // grams

    public DateTime? DeleteTime { get; set; }
}
