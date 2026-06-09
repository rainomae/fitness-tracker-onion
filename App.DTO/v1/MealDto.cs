namespace App.DTO.v1;

public class MealDto
{
    public Guid Id { get; set; }
    public string MealName { get; set; } = default!;
    public string? MealDesc { get; set; }
    public string? MealNutritionDesc { get; set; }
    public Guid UserId { get; set; }
    public Guid? CoachId { get; set; }
}
