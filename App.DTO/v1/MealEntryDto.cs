namespace App.DTO.v1;

public class MealEntryDto
{
    public Guid Id { get; set; }
    public Guid MealId { get; set; }
    public string? MealName { get; set; }
    public Guid? MealPlanId { get; set; }
    public Guid UserId { get; set; }
    public Guid? CoachId { get; set; }
    public DateTime MealEntryDate { get; set; }
    public List<IngredientInMealDto>? Ingredients { get; set; }
}
