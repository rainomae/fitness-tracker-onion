using App.BLL.Mappers;
using App.Contracts.BLL.Services;
using App.Contracts.DAL;
using App.DTO.v1;

namespace App.BLL.Services;

public class WorkoutEntryService : IWorkoutEntryService
{
    private readonly IAppUOW _uow;

    public WorkoutEntryService(IAppUOW uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<WorkoutEntryDto>> GetAllForUserAsync(Guid userId)
    {
        var entities = await _uow.WorkoutEntries.AllAsync(userId);
        return entities.Select(WorkoutEntryMapper.ToDto);
    }

    public async Task<WorkoutEntryDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var entity = await _uow.WorkoutEntries.FindAsync(id);
        if (entity == null || entity.UserId != userId) return null;
        return WorkoutEntryMapper.ToDto(entity);
    }

    public async Task<WorkoutEntryDto> CreateAsync(WorkoutEntryDto dto, Guid userId)
    {
        var entity = WorkoutEntryMapper.ToEntity(dto, userId);
        _uow.WorkoutEntries.Add(entity);
        await _uow.SaveChangesAsync();
        return WorkoutEntryMapper.ToDto(entity);
    }

    public async Task<WorkoutEntryDto> UpdateAsync(WorkoutEntryDto dto, Guid userId)
    {
        var entity = await _uow.WorkoutEntries.FindAsync(dto.Id, noTracking: false);
        if (entity == null || entity.UserId != userId)
            throw new KeyNotFoundException($"WorkoutEntry {dto.Id} not found for user {userId}.");
        WorkoutEntryMapper.UpdateEntity(entity, dto);
        _uow.WorkoutEntries.Update(entity);
        await _uow.SaveChangesAsync();
        return WorkoutEntryMapper.ToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var entity = await _uow.WorkoutEntries.FindAsync(id);
        if (entity == null || entity.UserId != userId) return false;
        await _uow.WorkoutEntries.RemoveAsync(id);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<WorkoutEntryDto>> GetEntriesWithSetsForUserAsync(Guid userId, string? search, DateTime? dateFrom, DateTime? dateTo)
    {
        var entries = (await _uow.WorkoutEntries.AllAsync(userId))
            .Where(we => we.DeleteTime == null)
            .AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            entries = entries.Where(we =>
                (we.Workout != null && we.Workout.WorkoutName.ToString().ToLower().Contains(s)) ||
                (we.Notes != null && we.Notes.ToLower().Contains(s)));
        }

        if (dateFrom.HasValue) entries = entries.Where(we => we.Since >= dateFrom.Value);
        if (dateTo.HasValue) entries = entries.Where(we => we.Since <= dateTo.Value);

        var entriesList = entries.OrderByDescending(we => we.Since).ToList();
        var entryIds = entriesList.Select(e => e.Id).ToList();

        var allFeedbacks = (await _uow.Feedbacks.AllAsync())
            .Where(f => f.WorkoutEntryId.HasValue && entryIds.Contains(f.WorkoutEntryId.Value) && f.DeleteTime == null)
            .ToList();

        var result = new List<WorkoutEntryDto>();
        foreach (var entry in entriesList)
        {
            var dto = new WorkoutEntryDto
            {
                Id = entry.Id,
                WorkoutId = entry.WorkoutId,
                WorkoutName = entry.Workout?.WorkoutName.ToString(),
                UserId = entry.UserId,
                CoachId = entry.CoachId,
                Since = entry.Since,
                Notes = entry.Notes,
                Sets = entry.WorkoutEntrySets?
                    .Where(s => s.DeleteTime == null)
                    .Select(s => new WorkoutEntrySetDto
                    {
                        Id = s.Id,
                        ExerciseId = s.ExerciseId,
                        ExerciseName = s.Exercise?.ExerciseName.ToString(),
                        Sets = s.Sets,
                        Reps = s.Reps,
                        Weight = s.Weight
                    }).ToList() ?? new List<WorkoutEntrySetDto>(),
                Feedbacks = allFeedbacks
                    .Where(f => f.WorkoutEntryId == entry.Id)
                    .Select(f => new FeedbackDto
                    {
                        Id = f.Id,
                        UserId = f.UserId,
                        CoachId = f.CoachId,
                        WorkoutEntryId = f.WorkoutEntryId,
                        MealEntryId = f.MealEntryId,
                        HealthEntryId = f.HealthEntryId,
                        FeedbackContent = f.FeedbackContent,
                        FeedbackTime = f.FeedbackTime,
                        CoachName = f.Coach != null ? $"{f.Coach.FirstName} {f.Coach.LastName}" : null
                    }).ToList()
            };
            result.Add(dto);
        }

        return result;
    }

    public async Task<IEnumerable<RecentWorkoutItemDto>> GetRecentWorkoutItemsForUserAsync(Guid userId, int count)
    {
        var entries = (await _uow.WorkoutEntries.AllAsync(userId))
            .Where(we => we.DeleteTime == null)
            .OrderByDescending(we => we.Since)
            .Take(count);

        return entries.Select(we => new RecentWorkoutItemDto
        {
            WorkoutId = we.WorkoutId,
            Name = we.Workout?.WorkoutName.ToString() ?? "",
            Date = we.Since.ToString("dd.MM")
        }).ToList();
    }

    public async Task<WorkoutEntryDto> LogWorkoutAsync(Guid userId, string workoutName, List<(Guid ExerciseId, int Sets, int Reps, decimal Weight)> sets, DateTime since, string? notes)
    {
        var name = string.IsNullOrWhiteSpace(workoutName) ? $"Workout {since:dd.MM.yyyy}" : workoutName;
        var workout = new App.Domain.Workout
        {
            Id = Guid.NewGuid(),
            WorkoutName = new Base.Domain.LangStr(name, "en"),
            UserId = userId
        };
        _uow.Workouts.Add(workout);
        await _uow.SaveChangesAsync();

        foreach (var set in sets.Where(s => s.ExerciseId != Guid.Empty))
        {
            _uow.ExercisesInWorkouts.Add(new App.Domain.ExerciseInWorkout
            {
                Id = Guid.NewGuid(),
                WorkoutId = workout.Id,
                ExerciseId = set.ExerciseId,
                Sets = set.Sets,
                Reps = set.Reps,
                Weight = set.Weight
            });
        }

        var entry = new App.Domain.WorkoutEntry
        {
            Id = Guid.NewGuid(),
            WorkoutId = workout.Id,
            UserId = userId,
            Since = since,
            Notes = notes
        };
        _uow.WorkoutEntries.Add(entry);

        foreach (var set in sets.Where(s => s.ExerciseId != Guid.Empty))
        {
            _uow.WorkoutEntrySets.Add(new App.Domain.WorkoutEntrySet
            {
                Id = Guid.NewGuid(),
                WorkoutEntryId = entry.Id,
                ExerciseId = set.ExerciseId,
                Sets = set.Sets,
                Reps = set.Reps,
                Weight = set.Weight
            });
        }
        await _uow.SaveChangesAsync();

        return WorkoutEntryMapper.ToDto(entry);
    }

    public async Task<WorkoutEntryEditDataDto?> GetEntryEditDataAsync(Guid entryId, Guid userId)
    {
        var entry = await _uow.WorkoutEntries.FindAsync(entryId);
        if (entry == null || entry.UserId != userId || entry.DeleteTime != null) return null;

        return new WorkoutEntryEditDataDto
        {
            Id = entry.Id,
            WorkoutId = entry.WorkoutId,
            WorkoutName = entry.Workout?.WorkoutName.ToString() ?? "",
            Since = entry.Since,
            Notes = entry.Notes,
            Sets = entry.WorkoutEntrySets?
                .Where(s => s.DeleteTime == null)
                .Select(s => new WorkoutEntrySetDto
                {
                    Id = s.Id,
                    ExerciseId = s.ExerciseId,
                    ExerciseName = s.Exercise?.ExerciseName.ToString(),
                    Sets = s.Sets,
                    Reps = s.Reps,
                    Weight = s.Weight
                }).ToList() ?? new List<WorkoutEntrySetDto>()
        };
    }

    public async Task<bool> UpdateEntryWithSetsAsync(Guid userId, Guid entryId, string? workoutName, List<(Guid ExerciseId, int Sets, int Reps, decimal Weight)> sets, DateTime since, string? notes)
    {
        var entry = await _uow.WorkoutEntries.FindAsync(entryId, noTracking: false);
        if (entry == null || entry.UserId != userId || entry.DeleteTime != null) return false;

        var workout = await _uow.Workouts.FindAsync(entry.WorkoutId, noTracking: false);
        if (workout != null && workout.UserId == userId && !string.IsNullOrWhiteSpace(workoutName))
        {
            workout.WorkoutName = new Base.Domain.LangStr(workoutName, "en");
            _uow.Workouts.Update(workout);
        }

        entry.Since = since;
        entry.Notes = notes;
        _uow.WorkoutEntries.Update(entry);

        var oldSets = (await _uow.WorkoutEntrySets.AllAsync())
            .Where(s => s.WorkoutEntryId == entry.Id && s.DeleteTime == null)
            .ToList();
        foreach (var s in oldSets)
        {
            var tracked = await _uow.WorkoutEntrySets.FindAsync(s.Id, noTracking: false);
            if (tracked != null)
            {
                tracked.DeleteTime = DateTime.UtcNow;
                _uow.WorkoutEntrySets.Update(tracked);
            }
        }

        foreach (var set in sets.Where(s => s.ExerciseId != Guid.Empty))
        {
            _uow.WorkoutEntrySets.Add(new App.Domain.WorkoutEntrySet
            {
                Id = Guid.NewGuid(),
                WorkoutEntryId = entry.Id,
                ExerciseId = set.ExerciseId,
                Sets = set.Sets,
                Reps = set.Reps,
                Weight = set.Weight
            });
        }

        await _uow.SaveChangesAsync();
        return true;
    }
}
