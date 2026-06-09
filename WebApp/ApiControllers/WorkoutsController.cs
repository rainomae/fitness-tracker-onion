using System.Security.Claims;
using App.Contracts.BLL;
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
public class WorkoutsController : ControllerBase
{
    private readonly IAppBLL _bll;

    public WorkoutsController(IAppBLL bll)
    {
        _bll = bll;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkoutDto>>> GetWorkouts()
    {
        var userId = GetUserId();
        var workouts = await _bll.Workouts.GetAllForUserAsync(userId);
        return Ok(workouts);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<WorkoutDto>> GetWorkout(Guid id)
    {
        var userId = GetUserId();
        var workout = await _bll.Workouts.GetByIdAsync(id, userId);
        if (workout == null) return NotFound();
        return Ok(workout);
    }

    [HttpPost]
    public async Task<ActionResult<WorkoutDto>> PostWorkout([FromBody] WorkoutDto dto)
    {
        var userId = GetUserId();
        var created = await _bll.Workouts.CreateAsync(dto, userId);
        return CreatedAtAction(nameof(GetWorkout), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutWorkout(Guid id, [FromBody] WorkoutDto dto)
    {
        var userId = GetUserId();
        var existing = await _bll.Workouts.GetByIdAsync(id, userId);
        if (existing == null) return NotFound();

        dto.Id = id;
        try
        {
            await _bll.Workouts.UpdateAsync(dto, userId);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteWorkout(Guid id)
    {
        var userId = GetUserId();
        var deleted = await _bll.Workouts.DeleteAsync(id, userId);
        if (!deleted) return NotFound();
        return NoContent();
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
