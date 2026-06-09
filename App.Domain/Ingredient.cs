using Base.Domain;

namespace App.Domain;

public class Ingredient : BaseEntity
{
    public LangStr IngredientName { get; set; } = new LangStr();
    public LangStr? IngredientDesc { get; set; }

    public decimal Kcal_100g { get; set; }
    public decimal Protein_100g { get; set; }
    public decimal Fat_100g { get; set; }
    public decimal Carbs_100g { get; set; }

    public DateTime? DeleteTime { get; set; }

    // Navigation
    public ICollection<IngredientInMeal>? IngredientsInMeal { get; set; }
}
