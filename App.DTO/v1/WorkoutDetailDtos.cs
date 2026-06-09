namespace App.DTO.v1;

public class RecentWorkoutItemDto
{
    public Guid WorkoutId { get; set; }
    public string Name { get; set; } = "";
    public string Date { get; set; } = "";
}

public class ExerciseLibraryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
}

public class WorkoutEntryEditDataDto
{
    public Guid Id { get; set; }
    public Guid WorkoutId { get; set; }
    public string WorkoutName { get; set; } = "";
    public DateTime Since { get; set; }
    public string? Notes { get; set; }
    public List<WorkoutEntrySetDto> Sets { get; set; } = new();
}
