using App.DTO.v1;

namespace App.Contracts.BLL.Services;

public interface IWorkoutEntryService
{
    Task<IEnumerable<WorkoutEntryDto>> GetAllForUserAsync(Guid userId);
    Task<WorkoutEntryDto?> GetByIdAsync(Guid id, Guid userId);
    Task<WorkoutEntryDto> CreateAsync(WorkoutEntryDto dto, Guid userId);
    Task<WorkoutEntryDto> UpdateAsync(WorkoutEntryDto dto, Guid userId);
    Task<bool> DeleteAsync(Guid id, Guid userId);
    Task<IEnumerable<WorkoutEntryDto>> GetEntriesWithSetsForUserAsync(Guid userId, string? search, DateTime? dateFrom, DateTime? dateTo);
    Task<IEnumerable<RecentWorkoutItemDto>> GetRecentWorkoutItemsForUserAsync(Guid userId, int count);
    Task<WorkoutEntryDto> LogWorkoutAsync(Guid userId, string workoutName, List<(Guid ExerciseId, int Sets, int Reps, decimal Weight)> sets, DateTime since, string? notes);
    Task<WorkoutEntryEditDataDto?> GetEntryEditDataAsync(Guid entryId, Guid userId);
    Task<bool> UpdateEntryWithSetsAsync(Guid userId, Guid entryId, string? workoutName, List<(Guid ExerciseId, int Sets, int Reps, decimal Weight)> sets, DateTime since, string? notes);
}
