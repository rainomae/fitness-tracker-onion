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
public class HealthEntriesController : ControllerBase
{
    private readonly IAppBLL _bll;

    public HealthEntriesController(IAppBLL bll)
    {
        _bll = bll;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HealthEntryDto>>> GetHealthEntries()
    {
        return Ok(await _bll.HealthEntries.GetAllForUserAsync(GetUserId()));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HealthEntryDto>> GetHealthEntry(Guid id)
    {
        var entry = await _bll.HealthEntries.GetByIdAsync(id, GetUserId());
        if (entry == null) return NotFound();
        return Ok(entry);
    }

    [HttpPost]
    public async Task<ActionResult<HealthEntryDto>> PostHealthEntry([FromBody] HealthEntryDto dto)
    {
        dto.Since = dto.Since.ToUniversalTime();
        var result = await _bll.HealthEntries.CreateAsync(dto, GetUserId());
        return CreatedAtAction(nameof(GetHealthEntry), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutHealthEntry(Guid id, [FromBody] HealthEntryDto dto)
    {
        if (id != dto.Id) return BadRequest();
        try
        {
            dto.Since = dto.Since.ToUniversalTime();
            await _bll.HealthEntries.UpdateAsync(dto, GetUserId());
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHealthEntry(Guid id)
    {
        var deleted = await _bll.HealthEntries.DeleteAsync(id, GetUserId());
        if (!deleted) return NotFound();
        return NoContent();
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
