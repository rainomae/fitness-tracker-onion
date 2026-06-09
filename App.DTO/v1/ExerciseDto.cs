namespace App.DTO.v1;

public class ExerciseDto
{
    public Guid Id { get; set; }
    public string ExerciseName { get; set; } = default!;
    public string? ExerciseType { get; set; }
    public string? ExerciseDesc { get; set; }
}
