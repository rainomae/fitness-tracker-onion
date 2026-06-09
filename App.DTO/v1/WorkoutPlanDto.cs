namespace App.DTO.v1;

public class WorkoutPlanDto
{
    public Guid Id { get; set; }
    public string WorkoutPlanName { get; set; } = default!;
    public string? WorkoutPlanDesc { get; set; }
    public DateTime Since { get; set; }
    public DateTime? Until { get; set; }
    public Guid UserId { get; set; }
    public Guid? CoachId { get; set; }
}
