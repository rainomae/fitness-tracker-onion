namespace App.DTO.v1;

public class FeedbackDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid CoachId { get; set; }
    public Guid? WorkoutEntryId { get; set; }
    public Guid? MealEntryId { get; set; }
    public Guid? HealthEntryId { get; set; }
    public string FeedbackContent { get; set; } = default!;
    public DateTime FeedbackTime { get; set; }
    public string? CoachName { get; set; }
}
