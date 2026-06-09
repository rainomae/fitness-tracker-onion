using Base.Domain;
using App.Domain.Identity;

namespace App.Domain;

public class Goal : BaseEntity
{
    public Guid UserId { get; set; }
    public AppUser? User { get; set; }

    public Guid? CoachId { get; set; }
    public AppUser? Coach { get; set; }

    public LangStr GoalName { get; set; } = new LangStr();
    public LangStr? GoalDesc { get; set; }

    public string? GoalType { get; set; } // "weight", "performance", etc.

    public DateTime StartLine { get; set; }
    public DateTime Deadline { get; set; }

    public decimal GoalCurrentAmount { get; set; }
    public decimal GoalTargetAmount { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime? DeleteTime { get; set; }

    // Navigation
    public ICollection<WorkoutPlanAndGoalRelation>? WorkoutPlanAndGoalRelations { get; set; }
    public ICollection<MealPlanAndGoalRelation>? MealPlanAndGoalRelations { get; set; }
}
