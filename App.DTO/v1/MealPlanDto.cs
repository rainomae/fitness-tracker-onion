namespace App.DTO.v1;

public class MealPlanDto
{
    public Guid Id { get; set; }
    public string MealPlanName { get; set; } = default!;
    public string? MealPlanDesc { get; set; }
    public DateTime Since { get; set; }
    public DateTime? Until { get; set; }
    public int? DailyKcalTarget { get; set; }
    public int? DailyProteinTarget { get; set; }
    public Guid UserId { get; set; }
    public Guid? CoachId { get; set; }
}
