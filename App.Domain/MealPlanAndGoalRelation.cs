using Base.Domain;

namespace App.Domain;

public class MealPlanAndGoalRelation : BaseEntity
{
    public Guid MealPlanId { get; set; }
    public MealPlan? MealPlan { get; set; }

    public Guid GoalId { get; set; }
    public Goal? Goal { get; set; }

    public DateTime? DeleteTime { get; set; }
}
