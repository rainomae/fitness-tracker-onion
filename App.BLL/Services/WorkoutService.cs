using App.BLL.Mappers;
using App.Contracts.BLL.Services;
using App.Contracts.DAL;
using App.DTO.v1;

namespace App.BLL.Services;

public class WorkoutService : IWorkoutService
{
    private readonly IAppUOW _uow;

    public WorkoutService(IAppUOW uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<WorkoutDto>> GetAllForUserAsync(Guid userId)
    {
        var entities = await _uow.Workouts.AllAsync(userId);
        return entities.Select(WorkoutMapper.ToDto);
    }

    public async Task<WorkoutDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var entity = await _uow.Workouts.FindAsync(id);
        if (entity == null || entity.UserId != userId) return null;
        return WorkoutMapper.ToDto(entity);
    }

    public async Task<WorkoutDto> CreateAsync(WorkoutDto dto, Guid userId)
    {
        var entity = WorkoutMapper.ToEntity(dto, userId);
        _uow.Workouts.Add(entity);
        await _uow.SaveChangesAsync();
        return WorkoutMapper.ToDto(entity);
    }

    public async Task<WorkoutDto> UpdateAsync(WorkoutDto dto, Guid userId)
    {
        var entity = await _uow.Workouts.FindAsync(dto.Id, noTracking: false);
        if (entity == null || entity.UserId != userId)
            throw new KeyNotFoundException($"Workout {dto.Id} not found for user {userId}.");
        WorkoutMapper.UpdateEntity(entity, dto);
        _uow.Workouts.Update(entity);
        await _uow.SaveChangesAsync();
        return WorkoutMapper.ToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var entity = await _uow.Workouts.FindAsync(id);
        if (entity == null || entity.UserId != userId) return false;
        await _uow.Workouts.RemoveAsync(id);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<ExerciseInWorkoutDto>> GetWorkoutExercisesAsync(Guid workoutId, Guid userId)
    {
        var workout = await _uow.Workouts.FindWithDetailsAsync(workoutId);
        if (workout == null || workout.UserId != userId || workout.DeleteTime != null)
            return Enumerable.Empty<ExerciseInWorkoutDto>();

        if (workout.ExercisesInWorkout == null) return Enumerable.Empty<ExerciseInWorkoutDto>();
        return workout.ExercisesInWorkout
            .Where(e => e.DeleteTime == null)
            .Select(e => new ExerciseInWorkoutDto
            {
                Id = e.Id,
                ExerciseId = e.ExerciseId,
                ExerciseName = e.Exercise?.ExerciseName.ToString(),
                ExerciseType = e.Exercise?.ExerciseType,
                Sets = e.Sets,
                Reps = e.Reps,
                Weight = e.Weight
            }).ToList();
    }
}
