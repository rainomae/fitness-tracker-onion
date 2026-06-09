using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels;

public class CreateGoalViewModel
{
    [Required, MaxLength(256)]
    public string GoalName { get; set; } = default!;

    public string? GoalDesc { get; set; }

    [MaxLength(64)]
    public string? GoalType { get; set; }

    [Required]
    public DateTime StartLine { get; set; } = DateTime.Today;

    [Required]
    public DateTime Deadline { get; set; } = DateTime.Today.AddMonths(3);

    [Required, Range(0, 9999)]
    public decimal GoalCurrentAmount { get; set; }

    [Required, Range(0, 9999)]
    public decimal GoalTargetAmount { get; set; }
}
