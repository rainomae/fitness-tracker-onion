using App.BLL.Mappers;
using App.Contracts.BLL.Services;
using App.Contracts.DAL;
using App.DTO.v1;

namespace App.BLL.Services;

public class WorkoutPlanService : IWorkoutPlanService
{
    private readonly IAppUOW _uow;

    public WorkoutPlanService(IAppUOW uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<WorkoutPlanDto>> GetAllForUserAsync(Guid userId)
    {
        var entities = await _uow.WorkoutPlans.AllAsync(userId);
        return entities.Select(WorkoutPlanMapper.ToDto);
    }

    public async Task<WorkoutPlanDto?> GetActiveForUserAsync(Guid userId)
    {
        var now = DateTime.UtcNow;
        var entity = (await _uow.WorkoutPlans.AllAsync(userId))
            .Where(wp => wp.Since <= now && (wp.Until == null || wp.Until >= now))
            .OrderByDescending(wp => wp.Since)
            .FirstOrDefault();
        return entity == null ? null : WorkoutPlanMapper.ToDto(entity);
    }

    public async Task<WorkoutPlanDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var entity = await _uow.WorkoutPlans.FindAsync(id);
        if (entity == null || entity.UserId != userId) return null;
        return WorkoutPlanMapper.ToDto(entity);
    }

    public async Task<WorkoutPlanDto> CreateAsync(WorkoutPlanDto dto, Guid userId)
    {
        var entity = WorkoutPlanMapper.ToEntity(dto, userId);
        _uow.WorkoutPlans.Add(entity);
        await _uow.SaveChangesAsync();
        return WorkoutPlanMapper.ToDto(entity);
    }

    public async Task<WorkoutPlanDto> UpdateAsync(WorkoutPlanDto dto, Guid userId)
    {
        var entity = await _uow.WorkoutPlans.FindAsync(dto.Id, noTracking: false);
        if (entity == null || entity.UserId != userId)
            throw new KeyNotFoundException($"WorkoutPlan {dto.Id} not found for user {userId}.");
        WorkoutPlanMapper.UpdateEntity(entity, dto);
        _uow.WorkoutPlans.Update(entity);
        await _uow.SaveChangesAsync();
        return WorkoutPlanMapper.ToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var entity = await _uow.WorkoutPlans.FindAsync(id);
        if (entity == null || entity.UserId != userId) return false;
        await _uow.WorkoutPlans.RemoveAsync(id);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<WorkoutPlanWithWorkoutsDto>> GetPlansWithWorkoutsForUserAsync(Guid userId)
    {
        var plans = (await _uow.WorkoutPlans.AllAsync(userId))
            .OrderByDescending(p => p.Since)
            .ToList();

        var allRelations = (await _uow.WorkoutPlanConfRelations.AllAsync())
            .Where(r => r.DeleteTime == null)
            .ToList();
        var allWorkouts = (await _uow.Workouts.AllAsync(userId)).ToList();
        var allEiws = (await _uow.ExercisesInWorkouts.AllAsync())
            .Where(e => e.DeleteTime == null)
            .ToList();
        var allExercises = (await _uow.Exercises.AllAsync()).ToList();

        var result = new List<WorkoutPlanWithWorkoutsDto>();
        foreach (var plan in plans)
        {
            var dto = new WorkoutPlanWithWorkoutsDto
            {
                Id = plan.Id,
                WorkoutPlanName = plan.WorkoutPlanName.ToString(),
                WorkoutPlanDesc = plan.WorkoutPlanDesc?.ToString(),
                Since = plan.Since,
                Until = plan.Until,
                UserId = plan.UserId,
                CoachId = plan.CoachId
            };

            var planWorkoutIds = allRelations
                .Where(r => r.WorkoutPlanId == plan.Id)
                .Select(r => r.WorkoutId)
                .ToList();

            foreach (var wid in planWorkoutIds)
            {
                var workout = allWorkouts.FirstOrDefault(w => w.Id == wid);
                if (workout == null) continue;
                var wwe = new WorkoutWithExercisesDto
                {
                    Id = workout.Id,
                    WorkoutName = workout.WorkoutName.ToString(),
                    WorkoutDesc = workout.WorkoutDesc?.ToString(),
                    UserId = workout.UserId,
                    CoachId = workout.CoachId,
                    Exercises = allEiws
                        .Where(e => e.WorkoutId == wid)
                        .Select(e =>
                        {
                            var ex = allExercises.FirstOrDefault(x => x.Id == e.ExerciseId);
                            return new ExerciseInWorkoutDto
                            {
                                Id = e.Id,
                                ExerciseId = e.ExerciseId,
                                ExerciseName = ex?.ExerciseName.ToString(),
                                ExerciseType = ex?.ExerciseType,
                                Sets = e.Sets,
                                Reps = e.Reps,
                                Weight = e.Weight
                            };
                        })
                        .ToList()
                };
                dto.Workouts.Add(wwe);
            }

            result.Add(dto);
        }

        return result;
    }

    public async Task<bool> AddWorkoutToPlanAsync(Guid userId, Guid planId, string workoutName, List<(Guid ExerciseId, int Sets, int Reps, decimal Weight)> exercises)
    {
        var plan = await _uow.WorkoutPlans.FindAsync(planId);
        if (plan == null || plan.UserId != userId || plan.DeleteTime != null) return false;

        var name = string.IsNullOrWhiteSpace(workoutName) ? $"Workout {DateTime.Now:dd.MM.yyyy}" : workoutName;
        var workout = new App.Domain.Workout
        {
            Id = Guid.NewGuid(),
            WorkoutName = new Base.Domain.LangStr(name, "en"),
            UserId = userId
        };
        _uow.Workouts.Add(workout);
        await _uow.SaveChangesAsync();

        foreach (var ex in exercises.Where(e => e.ExerciseId != Guid.Empty))
        {
            _uow.ExercisesInWorkouts.Add(new App.Domain.ExerciseInWorkout
            {
                Id = Guid.NewGuid(),
                WorkoutId = workout.Id,
                ExerciseId = ex.ExerciseId,
                Sets = ex.Sets,
                Reps = ex.Reps,
                Weight = ex.Weight
            });
        }

        _uow.WorkoutPlanConfRelations.Add(new App.Domain.WorkoutPlanAndConfRelation
        {
            Id = Guid.NewGuid(),
            WorkoutPlanId = planId,
            WorkoutId = workout.Id,
            WorkoutPlanDate = DateTime.UtcNow
        });
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<string?> GetPlanNameForUserAsync(Guid userId, Guid planId)
    {
        var plan = await _uow.WorkoutPlans.FindAsync(planId);
        if (plan == null || plan.UserId != userId || plan.DeleteTime != null) return null;
        return plan.WorkoutPlanName.ToString();
    }

    public async Task<IEnumerable<WorkoutPlanDto>> GetForCoachAndTraineeAsync(Guid coachId, Guid traineeId)
    {
        var plans = (await _uow.WorkoutPlans.AllAsync(traineeId))
            .Where(p => p.CoachId == coachId && p.DeleteTime == null)
            .OrderByDescending(p => p.Since);
        return plans.Select(WorkoutPlanMapper.ToDto);
    }

    public async Task<Guid?> CreateForTraineeAsync(Guid coachId, CreateWorkoutPlanRequestDto request)
    {
        var relation = await _uow.CoachTraineeRelations.GetRelationAsync(coachId, request.TraineeId);
        if (relation == null || relation.EndTime != null || relation.DeleteTime != null) return null;

        var plan = new App.Domain.WorkoutPlan
        {
            Id = Guid.NewGuid(),
            WorkoutPlanName = new Base.Domain.LangStr(request.PlanName, "en"),
            WorkoutPlanDesc = request.PlanDescription != null ? new Base.Domain.LangStr(request.PlanDescription, "en") : null,
            Since = request.Since,
            Until = request.Until,
            CoachId = coachId,
            UserId = request.TraineeId
        };
        _uow.WorkoutPlans.Add(plan);
        await _uow.SaveChangesAsync();

        foreach (var workoutVm in request.Workouts.Where(w => !string.IsNullOrWhiteSpace(w.WorkoutName)))
        {
            var workout = new App.Domain.Workout
            {
                Id = Guid.NewGuid(),
                WorkoutName = new Base.Domain.LangStr(workoutVm.WorkoutName, "en"),
                WorkoutDesc = workoutVm.WorkoutDesc != null ? new Base.Domain.LangStr(workoutVm.WorkoutDesc, "en") : null,
                CoachId = coachId,
                UserId = request.TraineeId
            };
            _uow.Workouts.Add(workout);
            await _uow.SaveChangesAsync();

            _uow.WorkoutPlanConfRelations.Add(new App.Domain.WorkoutPlanAndConfRelation
            {
                Id = Guid.NewGuid(),
                WorkoutPlanId = plan.Id,
                WorkoutId = workout.Id,
                WorkoutPlanDate = request.Since
            });

            foreach (var ex in workoutVm.Exercises.Where(e => e.ExerciseId != Guid.Empty))
            {
                _uow.ExercisesInWorkouts.Add(new App.Domain.ExerciseInWorkout
                {
                    Id = Guid.NewGuid(),
                    WorkoutId = workout.Id,
                    ExerciseId = ex.ExerciseId,
                    Sets = ex.Sets,
                    Reps = ex.Reps,
                    Weight = ex.Weight
                });
            }
            await _uow.SaveChangesAsync();
        }

        return plan.Id;
    }

    public async Task<WorkoutPlanWithWorkoutsDto?> GetPlanForCoachAsync(Guid planId, Guid coachId)
    {
        var plan = await _uow.WorkoutPlans.FindAsync(planId);
        if (plan == null || plan.CoachId != coachId || plan.DeleteTime != null) return null;

        var allRelations = (await _uow.WorkoutPlanConfRelations.AllAsync())
            .Where(r => r.WorkoutPlanId == planId && r.DeleteTime == null)
            .ToList();
        var workoutIds = allRelations.Select(r => r.WorkoutId).ToList();
        var workouts = (await _uow.Workouts.AllAsync(plan.UserId))
            .Where(w => workoutIds.Contains(w.Id))
            .ToList();
        var allEiws = (await _uow.ExercisesInWorkouts.AllAsync())
            .Where(e => e.DeleteTime == null && workoutIds.Contains(e.WorkoutId))
            .ToList();
        var allExercises = (await _uow.Exercises.AllAsync()).ToList();

        var dto = new WorkoutPlanWithWorkoutsDto
        {
            Id = plan.Id,
            WorkoutPlanName = plan.WorkoutPlanName.ToString(),
            WorkoutPlanDesc = plan.WorkoutPlanDesc?.ToString(),
            Since = plan.Since,
            Until = plan.Until,
            UserId = plan.UserId,
            CoachId = plan.CoachId
        };

        foreach (var workout in workouts)
        {
            var wwe = new WorkoutWithExercisesDto
            {
                Id = workout.Id,
                WorkoutName = workout.WorkoutName.ToString(),
                WorkoutDesc = workout.WorkoutDesc?.ToString(),
                UserId = workout.UserId,
                CoachId = workout.CoachId,
                Exercises = allEiws
                    .Where(e => e.WorkoutId == workout.Id)
                    .Select(e =>
                    {
                        var ex = allExercises.FirstOrDefault(x => x.Id == e.ExerciseId);
                        return new ExerciseInWorkoutDto
                        {
                            Id = e.Id,
                            ExerciseId = e.ExerciseId,
                            ExerciseName = ex?.ExerciseName.ToString(),
                            ExerciseType = ex?.ExerciseType,
                            Sets = e.Sets,
                            Reps = e.Reps,
                            Weight = e.Weight
                        };
                    })
                    .ToList()
            };
            dto.Workouts.Add(wwe);
        }

        return dto;
    }

    public async Task<bool> UpdateForCoachAsync(Guid coachId, Guid planId, CreateWorkoutPlanRequestDto request)
    {
        var plan = await _uow.WorkoutPlans.FindAsync(planId, noTracking: false);
        if (plan == null || plan.CoachId != coachId || plan.DeleteTime != null) return false;

        plan.WorkoutPlanName = new Base.Domain.LangStr(request.PlanName, "en");
        plan.WorkoutPlanDesc = request.PlanDescription != null ? new Base.Domain.LangStr(request.PlanDescription, "en") : null;
        plan.Since = request.Since;
        plan.Until = request.Until;
        _uow.WorkoutPlans.Update(plan);

        var oldRelations = (await _uow.WorkoutPlanConfRelations.AllAsync())
            .Where(r => r.WorkoutPlanId == planId && r.DeleteTime == null)
            .ToList();
        foreach (var r in oldRelations)
        {
            var tracked = await _uow.WorkoutPlanConfRelations.FindAsync(r.Id, noTracking: false);
            if (tracked != null)
            {
                tracked.DeleteTime = DateTime.UtcNow;
                _uow.WorkoutPlanConfRelations.Update(tracked);
            }
        }
        await _uow.SaveChangesAsync();

        foreach (var workoutVm in request.Workouts.Where(w => !string.IsNullOrWhiteSpace(w.WorkoutName)))
        {
            var workout = new App.Domain.Workout
            {
                Id = Guid.NewGuid(),
                WorkoutName = new Base.Domain.LangStr(workoutVm.WorkoutName, "en"),
                WorkoutDesc = workoutVm.WorkoutDesc != null ? new Base.Domain.LangStr(workoutVm.WorkoutDesc, "en") : null,
                CoachId = coachId,
                UserId = plan.UserId
            };
            _uow.Workouts.Add(workout);
            await _uow.SaveChangesAsync();

            _uow.WorkoutPlanConfRelations.Add(new App.Domain.WorkoutPlanAndConfRelation
            {
                Id = Guid.NewGuid(),
                WorkoutPlanId = planId,
                WorkoutId = workout.Id,
                WorkoutPlanDate = request.Since
            });

            foreach (var ex in workoutVm.Exercises.Where(e => e.ExerciseId != Guid.Empty))
            {
                _uow.ExercisesInWorkouts.Add(new App.Domain.ExerciseInWorkout
                {
                    Id = Guid.NewGuid(),
                    WorkoutId = workout.Id,
                    ExerciseId = ex.ExerciseId,
                    Sets = ex.Sets,
                    Reps = ex.Reps,
                    Weight = ex.Weight
                });
            }
            await _uow.SaveChangesAsync();
        }

        return true;
    }

    public async Task<bool> DeleteForCoachAsync(Guid planId, Guid coachId)
    {
        var plan = await _uow.WorkoutPlans.FindAsync(planId, noTracking: false);
        if (plan == null || plan.CoachId != coachId || plan.DeleteTime != null) return false;

        plan.DeleteTime = DateTime.UtcNow;
        _uow.WorkoutPlans.Update(plan);
        await _uow.SaveChangesAsync();
        return true;
    }
}
