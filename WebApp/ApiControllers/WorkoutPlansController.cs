using System.Security.Claims;
using App.Contracts.BLL;
using App.Contracts.DAL;
using App.Domain;
using App.DTO.v1;
using Asp.Versioning;
using Base.Domain;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[ApiController]
[Route("/api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class WorkoutPlansController : ControllerBase
{
    private readonly IAppBLL _bll;
    private readonly IAppUOW _uow;

    public WorkoutPlansController(IAppBLL bll, IAppUOW uow)
    {
        _bll = bll;
        _uow = uow;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkoutPlanWithWorkoutsDto>>> GetMyPlans()
    {
        var userId = GetUserId();
        var plans = (await _uow.WorkoutPlans.AllAsync(userId))
            .OrderByDescending(p => p.Since)
            .ToList();

        var result = new List<WorkoutPlanWithWorkoutsDto>();
        foreach (var plan in plans) result.Add(await BuildDto(plan));
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<WorkoutPlanWithWorkoutsDto>> GetPlan(Guid id)
    {
        var userId = GetUserId();
        var plan = await _uow.WorkoutPlans.FindAsync(id);
        if (plan == null || plan.DeleteTime != null) return NotFound();
        if (plan.UserId != userId && plan.CoachId != userId) return NotFound();
        return Ok(await BuildDto(plan));
    }

    [HttpGet("trainee/{traineeId}")]
    [Authorize(Roles = "coach,admin")]
    public async Task<ActionResult<IEnumerable<WorkoutPlanWithWorkoutsDto>>> GetPlansForTrainee(Guid traineeId)
    {
        var coachId = GetUserId();
        if (!await HasRelation(coachId, traineeId)) return Forbid();

        var allPlans = await _uow.WorkoutPlans.AllAsync(traineeId);
        var plans = allPlans
            .Where(p => p.CoachId == coachId && p.DeleteTime == null)
            .OrderByDescending(p => p.Since)
            .ToList();

        var result = new List<WorkoutPlanWithWorkoutsDto>();
        foreach (var plan in plans) result.Add(await BuildDto(plan));
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "coach,admin")]
    public async Task<ActionResult<WorkoutPlanWithWorkoutsDto>> PostPlan([FromBody] CreateWorkoutPlanRequestDto dto)
    {
        var coachId = GetUserId();
        if (!await HasRelation(coachId, dto.TraineeId)) return Forbid();

        var plan = new WorkoutPlan
        {
            WorkoutPlanName = new LangStr(dto.PlanName, "en"),
            WorkoutPlanDesc = dto.PlanDescription != null ? new LangStr(dto.PlanDescription, "en") : null,
            Since = dto.Since.ToUniversalTime(),
            Until = dto.Until?.ToUniversalTime(),
            CoachId = coachId,
            UserId = dto.TraineeId
        };
        _uow.WorkoutPlans.Add(plan);
        await _uow.SaveChangesAsync();

        foreach (var workoutVm in dto.Workouts.Where(w => !string.IsNullOrWhiteSpace(w.WorkoutName)))
        {
            var workout = new Workout
            {
                WorkoutName = new LangStr(workoutVm.WorkoutName, "en"),
                WorkoutDesc = workoutVm.WorkoutDesc != null ? new LangStr(workoutVm.WorkoutDesc, "en") : null,
                CoachId = coachId,
                UserId = dto.TraineeId
            };
            _uow.Workouts.Add(workout);
            await _uow.SaveChangesAsync();

            _uow.WorkoutPlanConfRelations.Add(new WorkoutPlanAndConfRelation
            {
                WorkoutPlanId = plan.Id,
                WorkoutId = workout.Id,
                WorkoutPlanDate = dto.Since.ToUniversalTime()
            });

            foreach (var ex in workoutVm.Exercises.Where(e => e.ExerciseId != Guid.Empty))
            {
                _uow.ExercisesInWorkouts.Add(new ExerciseInWorkout
                {
                    WorkoutId = workout.Id,
                    ExerciseId = ex.ExerciseId,
                    Sets = ex.Sets,
                    Reps = ex.Reps,
                    Weight = ex.Weight
                });
            }
            await _uow.SaveChangesAsync();
        }
        return CreatedAtAction(nameof(GetPlan), new { id = plan.Id }, await BuildDto(plan));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "coach,admin")]
    public async Task<IActionResult> PutPlan(Guid id, [FromBody] CreateWorkoutPlanRequestDto dto)
    {
        var coachId = GetUserId();
        var plan = await _uow.WorkoutPlans.FindAsync(id, noTracking: false);
        if (plan == null || plan.CoachId != coachId || plan.DeleteTime != null) return NotFound();

        plan.WorkoutPlanName = new LangStr(dto.PlanName, "en");
        plan.WorkoutPlanDesc = dto.PlanDescription != null ? new LangStr(dto.PlanDescription, "en") : null;
        plan.Since = dto.Since.ToUniversalTime();
        plan.Until = dto.Until?.ToUniversalTime();
        _uow.WorkoutPlans.Update(plan);
        await _uow.SaveChangesAsync();

        var oldRels = (await _uow.WorkoutPlanConfRelations.AllAsync())
            .Where(r => r.WorkoutPlanId == id && r.DeleteTime == null)
            .ToList();
        foreach (var r in oldRels)
        {
            r.DeleteTime = DateTime.UtcNow;
            _uow.WorkoutPlanConfRelations.Update(r);
        }
        await _uow.SaveChangesAsync();

        foreach (var workoutVm in dto.Workouts.Where(w => !string.IsNullOrWhiteSpace(w.WorkoutName)))
        {
            var workout = new Workout
            {
                WorkoutName = new LangStr(workoutVm.WorkoutName, "en"),
                WorkoutDesc = workoutVm.WorkoutDesc != null ? new LangStr(workoutVm.WorkoutDesc, "en") : null,
                CoachId = coachId,
                UserId = plan.UserId
            };
            _uow.Workouts.Add(workout);
            await _uow.SaveChangesAsync();

            _uow.WorkoutPlanConfRelations.Add(new WorkoutPlanAndConfRelation
            {
                WorkoutPlanId = id,
                WorkoutId = workout.Id,
                WorkoutPlanDate = dto.Since.ToUniversalTime()
            });

            foreach (var ex in workoutVm.Exercises.Where(e => e.ExerciseId != Guid.Empty))
            {
                _uow.ExercisesInWorkouts.Add(new ExerciseInWorkout
                {
                    WorkoutId = workout.Id,
                    ExerciseId = ex.ExerciseId,
                    Sets = ex.Sets,
                    Reps = ex.Reps,
                    Weight = ex.Weight
                });
            }
            await _uow.SaveChangesAsync();
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "coach,admin")]
    public async Task<IActionResult> DeletePlan(Guid id)
    {
        var coachId = GetUserId();
        var plan = await _uow.WorkoutPlans.FindAsync(id, noTracking: false);
        if (plan == null || plan.CoachId != coachId || plan.DeleteTime != null) return NotFound();
        plan.DeleteTime = DateTime.UtcNow;
        _uow.WorkoutPlans.Update(plan);
        await _uow.SaveChangesAsync();
        return NoContent();
    }

    private async Task<WorkoutPlanWithWorkoutsDto> BuildDto(WorkoutPlan plan)
    {
        var allRels = await _uow.WorkoutPlanConfRelations.AllAsync();
        var rels = allRels
            .Where(r => r.WorkoutPlanId == plan.Id && r.DeleteTime == null)
            .ToList();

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

        foreach (var rel in rels)
        {
            if (rel.Workout == null) continue;
            var allExercises = await _uow.ExercisesInWorkouts.AllAsync();
            var exercises = allExercises
                .Where(e => e.WorkoutId == rel.WorkoutId && e.DeleteTime == null)
                .ToList();
            dto.Workouts.Add(new WorkoutWithExercisesDto
            {
                Id = rel.Workout.Id,
                WorkoutName = rel.Workout.WorkoutName.ToString(),
                WorkoutDesc = rel.Workout.WorkoutDesc?.ToString(),
                WorkoutType = rel.Workout.WorkoutType,
                UserId = rel.Workout.UserId,
                CoachId = rel.Workout.CoachId,
                Exercises = exercises.Select(e => new ExerciseInWorkoutDto
                {
                    Id = e.Id,
                    ExerciseId = e.ExerciseId,
                    ExerciseName = e.Exercise?.ExerciseName.ToString(),
                    ExerciseType = e.Exercise?.ExerciseType,
                    Sets = e.Sets,
                    Reps = e.Reps,
                    Weight = e.Weight,
                    ValueUnit = e.ValueUnit
                }).ToList()
            });
        }
        return dto;
    }

    private async Task<bool> HasRelation(Guid coachId, Guid traineeId)
    {
        var relation = await _uow.CoachTraineeRelations.GetRelationAsync(coachId, traineeId);
        return relation != null && relation.EndTime == null && relation.DeleteTime == null;
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
