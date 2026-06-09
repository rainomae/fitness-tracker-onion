using Base.Domain;
using App.Domain.Identity;

namespace App.Domain;

public class Workout : BaseEntity
{
    public LangStr WorkoutName { get; set; } = new LangStr();
    public LangStr? WorkoutDesc { get; set; }
    public string? WorkoutType { get; set; }

    public Guid? CoachId { get; set; }
    public AppUser? Coach { get; set; }

    public Guid UserId { get; set; }
    public AppUser? User { get; set; }

    public DateTime? DeleteTime { get; set; }

    // Navigation
    public ICollection<ExerciseInWorkout>? ExercisesInWorkout { get; set; }
    public ICollection<WorkoutEntry>? WorkoutEntries { get; set; }
}
