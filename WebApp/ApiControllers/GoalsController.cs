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
public class GoalsController : ControllerBase
{
    private readonly IAppBLL _bll;

    public GoalsController(IAppBLL bll)
    {
        _bll = bll;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GoalDto>>> GetGoals()
    {
        return Ok(await _bll.Goals.GetAllForUserAsync(GetUserId()));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GoalDto>> GetGoal(Guid id)
    {
        var goal = await _bll.Goals.GetByIdAsync(id, GetUserId());
        if (goal == null) return NotFound();
        return Ok(goal);
    }

    [HttpPost]
    public async Task<ActionResult<GoalDto>> PostGoal([FromBody] GoalDto dto)
    {
        dto.StartLine = dto.StartLine.ToUniversalTime();
        dto.Deadline = dto.Deadline.ToUniversalTime();
        var result = await _bll.Goals.CreateAsync(dto, GetUserId());
        return CreatedAtAction(nameof(GetGoal), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutGoal(Guid id, [FromBody] GoalDto dto)
    {
        if (id != dto.Id) return BadRequest();
        try
        {
            dto.StartLine = dto.StartLine.ToUniversalTime();
            dto.Deadline = dto.Deadline.ToUniversalTime();
            await _bll.Goals.UpdateAsync(dto, GetUserId());
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGoal(Guid id)
    {
        var deleted = await _bll.Goals.DeleteAsync(id, GetUserId());
        if (!deleted) return NotFound();
        return NoContent();
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
