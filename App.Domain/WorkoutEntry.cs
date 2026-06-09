using Base.Domain;
using App.Domain.Identity;

namespace App.Domain;

public class WorkoutEntry : BaseEntity
{
    public Guid WorkoutId { get; set; }
    public Workout? Workout { get; set; }

    public Guid UserId { get; set; }
    public AppUser? User { get; set; }

    public Guid? CoachId { get; set; }
    public AppUser? Coach { get; set; }

    public DateTime Since { get; set; }
    public string? Notes { get; set; }

    public DateTime? DeleteTime { get; set; }

    // Actual sets/reps/weight logged (overrides the plan)
    public ICollection<WorkoutEntrySet>? WorkoutEntrySets { get; set; }
    public ICollection<Feedback>? Feedbacks { get; set; }
}
