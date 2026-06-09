using System.ComponentModel.DataAnnotations;
using App.DTO.v1;

namespace WebApp.ViewModels;

public class LogWorkoutViewModel
{
    public Guid? EntryId { get; set; }

    public Guid? WorkoutId { get; set; }

    public string? WorkoutName { get; set; }

    [Required]
    public DateTime Since { get; set; } = DateTime.Today;

    public string? Notes { get; set; }

    public List<LogWorkoutSetViewModel> Sets { get; set; } = new();

    public List<WorkoutDto> AvailableWorkouts { get; set; } = new();

    public List<RecentWorkoutItemDto> RecentWorkouts { get; set; } = new();
}

public class LogWorkoutSetViewModel
{
    public Guid ExerciseId { get; set; }
    public string ExerciseName { get; set; } = "";
    public int Sets { get; set; }
    public int Reps { get; set; }
    public decimal Weight { get; set; }
}
