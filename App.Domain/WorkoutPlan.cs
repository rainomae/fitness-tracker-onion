using Base.Domain;
using App.Domain.Identity;

namespace App.Domain;

public class WorkoutPlan : BaseEntity
{
    public LangStr WorkoutPlanName { get; set; } = new LangStr();
    public LangStr? WorkoutPlanDesc { get; set; }

    public DateTime Since { get; set; }
    public DateTime? Until { get; set; }

    public Guid? CoachId { get; set; }
    public AppUser? Coach { get; set; }

    public Guid UserId { get; set; }
    public AppUser? User { get; set; }

    public DateTime? DeleteTime { get; set; }

    // Navigation
    public ICollection<WorkoutPlanAndConfRelation>? WorkoutPlanAndConfRelations { get; set; }
    public ICollection<WorkoutPlanAndGoalRelation>? WorkoutPlanAndGoalRelations { get; set; }
}
