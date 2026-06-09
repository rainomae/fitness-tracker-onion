using App.DTO.v1;

namespace App.Contracts.BLL.Services;

public interface IWorkoutPlanService
{
    Task<IEnumerable<WorkoutPlanDto>> GetAllForUserAsync(Guid userId);
    Task<WorkoutPlanDto?> GetActiveForUserAsync(Guid userId);
    Task<WorkoutPlanDto?> GetByIdAsync(Guid id, Guid userId);
    Task<WorkoutPlanDto> CreateAsync(WorkoutPlanDto dto, Guid userId);
    Task<WorkoutPlanDto> UpdateAsync(WorkoutPlanDto dto, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
    Task<IEnumerable<WorkoutPlanWithWorkoutsDto>> GetPlansWithWorkoutsForUserAsync(Guid userId);
    Task<bool> AddWorkoutToPlanAsync(Guid userId, Guid planId, string workoutName, List<(Guid ExerciseId, int Sets, int Reps, decimal Weight)> exercises);
    Task<string?> GetPlanNameForUserAsync(Guid userId, Guid planId);
    Task<IEnumerable<WorkoutPlanDto>> GetForCoachAndTraineeAsync(Guid coachId, Guid traineeId);
    Task<Guid?> CreateForTraineeAsync(Guid coachId, CreateWorkoutPlanRequestDto request);
    Task<WorkoutPlanWithWorkoutsDto?> GetPlanForCoachAsync(Guid planId, Guid coachId);
    Task<bool> UpdateForCoachAsync(Guid coachId, Guid planId, CreateWorkoutPlanRequestDto request);
    Task<bool> DeleteForCoachAsync(Guid planId, Guid coachId);
}
