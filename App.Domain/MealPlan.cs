using Base.Domain;
using App.Domain.Identity;

namespace App.Domain;

public class MealPlan : BaseEntity
{
    public LangStr MealPlanName { get; set; } = new LangStr();
    public LangStr? MealPlanDesc { get; set; }
    public string? MealNutritionDesc { get; set; }

    public DateTime Since { get; set; }
    public DateTime? Until { get; set; }

    public int? DailyKcalTarget { get; set; }
    public int? DailyProteinTarget { get; set; }

    public Guid? CoachId { get; set; }
    public AppUser? Coach { get; set; }

    public Guid UserId { get; set; }
    public AppUser? User { get; set; }

    public DateTime? DeleteTime { get; set; }

    // Navigation
    public ICollection<MealEntry>? MealEntries { get; set; }
    public ICollection<MealPlanAndGoalRelation>? MealPlanAndGoalRelations { get; set; }
}
