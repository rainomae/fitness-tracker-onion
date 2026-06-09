namespace App.DTO.v1;

public class IngredientDetailDto
{
    public Guid IngredientId { get; set; }
    public string Name { get; set; } = "";
    public decimal AmountG { get; set; }
    public decimal Calories { get; set; }
    public decimal Protein { get; set; }
    public decimal Fat { get; set; }
    public decimal Carbs { get; set; }
}

public class MealEntryWithMacrosDto
{
    public Guid Id { get; set; }
    public Guid MealId { get; set; }
    public string MealName { get; set; } = "";
    public DateTime MealEntryDate { get; set; }
    public decimal Calories { get; set; }
    public decimal Protein { get; set; }
    public decimal Fat { get; set; }
    public decimal Carbs { get; set; }
    public List<IngredientDetailDto> IngredientDetails { get; set; } = new();
}

public class MealWithMacrosDto
{
    public Guid Id { get; set; }
    public string MealName { get; set; } = "";
    public decimal Calories { get; set; }
    public decimal Protein { get; set; }
    public decimal Fat { get; set; }
    public decimal Carbs { get; set; }
    public List<IngredientDetailDto> IngredientDetails { get; set; } = new();
}

public class MealPlanWithMacroMealsDto
{
    public Guid Id { get; set; }
    public string MealPlanName { get; set; } = "";
    public string? MealPlanDesc { get; set; }
    public string? MealNutritionDesc { get; set; }
    public DateTime Since { get; set; }
    public DateTime? Until { get; set; }
    public int? DailyKcalTarget { get; set; }
    public int? DailyProteinTarget { get; set; }
    public Guid? CoachId { get; set; }
    public List<MealWithMacrosDto> Meals { get; set; } = new();
}

public class RecentMealItemDto
{
    public Guid MealId { get; set; }
    public string Name { get; set; } = "";
    public string Date { get; set; } = "";
}

public class IngredientLibraryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Kcal_100g { get; set; }
    public decimal Protein_100g { get; set; }
    public decimal Fat_100g { get; set; }
    public decimal Carbs_100g { get; set; }
}

public class LogMealRequest
{
    public Guid UserId { get; set; }
    public Guid? MealId { get; set; }
    public string? CustomMealName { get; set; }
    public DateTime MealEntryDate { get; set; }
    public List<(Guid IngredientId, decimal Amount)>? CustomIngredients { get; set; }
}

public class MealEntryEditDataDto
{
    public Guid Id { get; set; }
    public Guid MealId { get; set; }
    public string MealName { get; set; } = "";
    public DateTime MealEntryDate { get; set; }
    public List<(Guid IngredientId, decimal Amount)> Ingredients { get; set; } = new();
}
