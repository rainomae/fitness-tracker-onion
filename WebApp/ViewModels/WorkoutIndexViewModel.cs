using App.DTO.v1;

namespace WebApp.ViewModels;

public class WorkoutIndexViewModel
{
    public List<WorkoutPlanWithWorkoutsDto> ActivePlans { get; set; } = new();
    public List<WorkoutEntryDto> RecentEntries { get; set; } = new();
    public List<ExerciseDto> Exercises { get; set; } = new();
    public string? ActiveTab { get; set; } = "plan";

    public string? Search { get; set; }
    public string? DateFrom { get; set; }
    public string? DateTo { get; set; }
    public string? ExerciseTypeFilter { get; set; }
    public List<string> ExerciseTypes { get; set; } = new();
}
