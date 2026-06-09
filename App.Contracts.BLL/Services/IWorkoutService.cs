using App.DTO.v1;

namespace App.Contracts.BLL.Services;

public interface IWorkoutService
{
    Task<IEnumerable<WorkoutDto>> GetAllForUserAsync(Guid userId);
    Task<WorkoutDto?> GetByIdAsync(Guid id, Guid userId);
    Task<WorkoutDto> CreateAsync(WorkoutDto dto, Guid userId);
    Task<WorkoutDto> UpdateAsync(WorkoutDto dto, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
    Task<IEnumerable<ExerciseInWorkoutDto>> GetWorkoutExercisesAsync(Guid workoutId, Guid userId);
}
