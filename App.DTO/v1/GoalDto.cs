namespace App.DTO.v1;

public class GoalDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? CoachId { get; set; }
    public string GoalName { get; set; } = default!;
    public string? GoalDesc { get; set; }
    public string? GoalType { get; set; }
    public DateTime StartLine { get; set; }
    public DateTime Deadline { get; set; }
    public decimal GoalCurrentAmount { get; set; }
    public decimal GoalTargetAmount { get; set; }
    public bool IsCompleted { get; set; }
}
