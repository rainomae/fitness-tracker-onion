using Base.Domain;

namespace App.Domain;

public class WorkoutEntrySet : BaseEntity
{
    public Guid WorkoutEntryId { get; set; }
    public WorkoutEntry? WorkoutEntry { get; set; }

    public Guid ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }

    public int Sets { get; set; }
    public int Reps { get; set; }
    public decimal Weight { get; set; }
    public string ValueUnit { get; set; } = "kg";

    public DateTime? DeleteTime { get; set; }
}
