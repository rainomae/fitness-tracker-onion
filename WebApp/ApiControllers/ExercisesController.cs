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
public class ExercisesController : ControllerBase
{
    private readonly IAppBLL _bll;

    public ExercisesController(IAppBLL bll)
    {
        _bll = bll;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExerciseDto>>> GetExercises()
    {
        return Ok(await _bll.Exercises.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ExerciseDto>> GetExercise(Guid id)
    {
        var exercise = await _bll.Exercises.GetByIdAsync(id);
        if (exercise == null) return NotFound();
        return Ok(exercise);
    }

    [HttpPost]
    [Authorize(Roles = "admin,coach")]
    public async Task<ActionResult<ExerciseDto>> PostExercise([FromBody] ExerciseDto dto)
    {
        var result = await _bll.Exercises.CreateAsync(dto);
        return CreatedAtAction(nameof(GetExercise), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> PutExercise(Guid id, [FromBody] ExerciseDto dto)
    {
        if (id != dto.Id) return BadRequest();
        try
        {
            await _bll.Exercises.UpdateAsync(dto);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteExercise(Guid id)
    {
        var deleted = await _bll.Exercises.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
