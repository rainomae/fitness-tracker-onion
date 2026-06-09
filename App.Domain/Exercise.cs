using Base.Domain;

namespace App.Domain;

public class Exercise : BaseEntity
{
    public LangStr ExerciseName { get; set; } = new LangStr();
    public string? ExerciseType { get; set; } // e.g. "Chest", "Legs", "Arms", etc.
    public LangStr? ExerciseDesc { get; set; }
    public DateTime? DeleteTime { get; set; }

    // Navigation
    public ICollection<ExerciseInWorkout>? ExercisesInWorkouts { get; set; }
}
