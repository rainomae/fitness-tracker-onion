using Base.Domain;

namespace App.Domain;

public class WorkoutPlanAndGoalRelation : BaseEntity
{
    public Guid WorkoutPlanId { get; set; }
    public WorkoutPlan? WorkoutPlan { get; set; }

    public Guid GoalId { get; set; }
    public Goal? Goal { get; set; }

    public DateTime? DeleteTime { get; set; }
}
