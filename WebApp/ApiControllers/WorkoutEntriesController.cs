using System.Security.Claims;
using App.Contracts.BLL;
using App.Contracts.DAL;
using App.Domain;
using App.DTO.v1;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[ApiController]
[Route("/api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class WorkoutEntriesController : ControllerBase
{
    private readonly IAppBLL _bll;
    private readonly IAppUOW _uow;

    public WorkoutEntriesController(IAppBLL bll, IAppUOW uow)
    {
        _bll = bll;
        _uow = uow;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkoutEntryDto>>> GetWorkoutEntries(
        [FromQuery] string? search,
        [FromQuery] DateTime? dateFrom,
        [FromQuery] DateTime? dateTo)
    {
        var userId = GetUserId();
        var entries = await _uow.WorkoutEntries.AllAsync(userId);

        if (dateFrom.HasValue)
            entries = entries.Where(we => we.Since >= dateFrom.Value.ToUniversalTime());
        if (dateTo.HasValue)
            entries = entries.Where(we => we.Since <= dateTo.Value.ToUniversalTime().AddDays(1));

        var list = entries.OrderByDescending(we => we.Since).ToList();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLowerInvariant();
            list = list.Where(we =>
                (we.Workout != null && we.Workout.WorkoutName.ToString().ToLowerInvariant().Contains(s)) ||
                (we.Notes != null && we.Notes.ToLowerInvariant().Contains(s))
            ).ToList();
        }

        return Ok(list.Select(MapDto).ToList());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<WorkoutEntryDto>> GetWorkoutEntry(Guid id)
    {
        var userId = GetUserId();
        var entry = await _uow.WorkoutEntries.FindAsync(id);
        if (entry == null || entry.UserId != userId || entry.DeleteTime != null) return NotFound();
        return Ok(MapDto(entry));
    }

    [HttpPost]
    public async Task<ActionResult<WorkoutEntryDto>> PostWorkoutEntry([FromBody] WorkoutEntryDto dto)
    {
        var userId = GetUserId();
        var workout = await _bll.Workouts.GetByIdAsync(dto.WorkoutId, userId);
        if (workout == null) return Forbid();

        var entry = new WorkoutEntry
        {
            WorkoutId = dto.WorkoutId,
            UserId = userId,
            Since = dto.Since.ToUniversalTime(),
            Notes = dto.Notes
        };
        _uow.WorkoutEntries.Add(entry);
        await _uow.SaveChangesAsync();

        if (dto.Sets != null)
        {
            foreach (var s in dto.Sets)
            {
                _uow.WorkoutEntrySets.Add(new WorkoutEntrySet
                {
                    WorkoutEntryId = entry.Id,
                    ExerciseId = s.ExerciseId,
                    Sets = s.Sets,
                    Reps = s.Reps,
                    Weight = s.Weight,
                    ValueUnit = s.ValueUnit
                });
            }
            await _uow.SaveChangesAsync();
        }

        dto.Id = entry.Id;
        return CreatedAtAction(nameof(GetWorkoutEntry), new { id = entry.Id }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutWorkoutEntry(Guid id, [FromBody] WorkoutEntryDto dto)
    {
        var userId = GetUserId();
        var entry = await _uow.WorkoutEntries.FindAsync(id, noTracking: false);
        if (entry == null || entry.UserId != userId || entry.DeleteTime != null) return NotFound();

        entry.Since = dto.Since.ToUniversalTime();
        entry.Notes = dto.Notes;
        _uow.WorkoutEntries.Update(entry);

        if (entry.WorkoutEntrySets != null)
        {
            foreach (var s in entry.WorkoutEntrySets)
            {
                s.DeleteTime = DateTime.UtcNow;
                _uow.WorkoutEntrySets.Update(s);
            }
        }
        if (dto.Sets != null)
        {
            foreach (var s in dto.Sets)
            {
                _uow.WorkoutEntrySets.Add(new WorkoutEntrySet
                {
                    WorkoutEntryId = entry.Id,
                    ExerciseId = s.ExerciseId,
                    Sets = s.Sets,
                    Reps = s.Reps,
                    Weight = s.Weight,
                    ValueUnit = s.ValueUnit
                });
            }
        }
        await _uow.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteWorkoutEntry(Guid id)
    {
        var userId = GetUserId();
        var deleted = await _bll.WorkoutEntries.DeleteAsync(id, userId);
        if (!deleted) return NotFound();
        return NoContent();
    }

    private static WorkoutEntryDto MapDto(WorkoutEntry e) => new()
    {
        Id = e.Id,
        WorkoutId = e.WorkoutId,
        WorkoutName = e.Workout?.WorkoutName.ToString(),
        UserId = e.UserId,
        Since = e.Since,
        Notes = e.Notes,
        Sets = e.WorkoutEntrySets?.Where(s => s.DeleteTime == null).Select(s => new WorkoutEntrySetDto
        {
            Id = s.Id,
            ExerciseId = s.ExerciseId,
            ExerciseName = s.Exercise != null ? s.Exercise.ExerciseName.ToString() : null,
            Sets = s.Sets,
            Reps = s.Reps,
            Weight = s.Weight,
            ValueUnit = s.ValueUnit
        }).ToList(),
        Feedbacks = e.Feedbacks?.Where(f => f.DeleteTime == null).Select(f => new FeedbackDto
        {
            Id = f.Id,
            UserId = f.UserId,
            CoachId = f.CoachId,
            WorkoutEntryId = f.WorkoutEntryId,
            FeedbackContent = f.FeedbackContent,
            FeedbackTime = f.FeedbackTime,
            CoachName = f.Coach != null ? $"{f.Coach.FirstName} {f.Coach.LastName}" : null
        }).ToList()
    };

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
