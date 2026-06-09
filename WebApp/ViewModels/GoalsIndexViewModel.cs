using App.DTO.v1;

namespace WebApp.ViewModels;

public class GoalsIndexViewModel
{
    public int ActiveCount { get; set; }
    public int CompletedCount { get; set; }
    public int AverageProgress { get; set; }
    public List<GoalDto> ActiveGoals { get; set; } = new();
    public List<GoalDto> CompletedGoals { get; set; } = new();
}
