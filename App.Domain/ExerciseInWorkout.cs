using Base.Domain;

namespace App.Domain;

public class ExerciseInWorkout : BaseEntity
{
    public Guid WorkoutId { get; set; }
    public Workout? Workout { get; set; }

    public Guid ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }

    public int Sets { get; set; }
    public int Reps { get; set; }
    public decimal Weight { get; set; }
    public string ValueUnit { get; set; } = "kg";

    public DateTime? DeleteTime { get; set; }
}
