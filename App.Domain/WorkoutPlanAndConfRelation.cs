using Base.Domain;

namespace App.Domain;

public class WorkoutPlanAndConfRelation : BaseEntity
{
    public Guid WorkoutId { get; set; }
    public Workout? Workout { get; set; }

    public Guid WorkoutPlanId { get; set; }
    public WorkoutPlan? WorkoutPlan { get; set; }

    public DateTime WorkoutPlanDate { get; set; }
    public string? WorkoutEntryOrDate { get; set; }

    public DateTime? DeleteTime { get; set; }
}
