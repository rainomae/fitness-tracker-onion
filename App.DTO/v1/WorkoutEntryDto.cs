namespace App.DTO.v1;

public class WorkoutEntryDto
{
    public Guid Id { get; set; }
    public Guid WorkoutId { get; set; }
    public string? WorkoutName { get; set; }
    public Guid UserId { get; set; }
    public Guid? CoachId { get; set; }
    public DateTime Since { get; set; }
    public string? Notes { get; set; }
    public List<WorkoutEntrySetDto>? Sets { get; set; }
    public List<FeedbackDto>? Feedbacks { get; set; }
}

public class WorkoutEntrySetDto
{
    public Guid Id { get; set; }
    public Guid ExerciseId { get; set; }
    public string? ExerciseName { get; set; }
    public int Sets { get; set; }
    public int Reps { get; set; }
    public decimal Weight { get; set; }
    public string ValueUnit { get; set; } = "kg";
}
