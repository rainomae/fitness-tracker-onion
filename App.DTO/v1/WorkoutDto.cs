namespace App.DTO.v1;

public class WorkoutDto
{
    public Guid Id { get; set; }
    public string WorkoutName { get; set; } = default!;
    public string? WorkoutDesc { get; set; }
    public string? WorkoutType { get; set; }
    public Guid UserId { get; set; }
    public Guid? CoachId { get; set; }
}
