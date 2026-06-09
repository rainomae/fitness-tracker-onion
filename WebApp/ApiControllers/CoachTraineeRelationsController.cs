using System.Security.Claims;
using App.Contracts.BLL;
using App.Contracts.DAL;
using App.Domain;
using App.Domain.Identity;
using App.DTO.v1;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[ApiController]
[Route("/api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class CoachTraineeRelationsController : ControllerBase
{
    private readonly IAppBLL _bll;
    private readonly IAppUOW _uow;
    private readonly UserManager<AppUser> _userManager;

    public CoachTraineeRelationsController(IAppBLL bll, IAppUOW uow, UserManager<AppUser> userManager)
    {
        _bll = bll;
        _uow = uow;
        _userManager = userManager;
    }

    [HttpGet("my-coaches")]
    public async Task<ActionResult<IEnumerable<CoachTraineeRelationDto>>> GetMyCoaches()
    {
        var userId = GetUserId();
        var relations = await _bll.CoachTraineeRelations.GetActiveRelationsForTraineeAsync(userId);
        return Ok(relations);
    }

    [HttpGet("my-trainees")]
    [Authorize(Roles = "coach,admin")]
    public async Task<ActionResult<IEnumerable<CoachTraineeRelationDto>>> GetMyTrainees()
    {
        var userId = GetUserId();
        var trainees = await _bll.CoachTraineeRelations.GetTraineesForCoachAsync(userId);
        var filtered = trainees.Where(r => r.EndTime == null).ToList();
        return Ok(filtered);
    }

    [HttpGet("my-coach-history")]
    public async Task<ActionResult<IEnumerable<CoachTraineeRelationDto>>> GetMyCoachHistory()
    {
        var userId = GetUserId();
        var relations = await _bll.CoachTraineeRelations.GetEndedRelationsForTraineeAsync(userId);
        return Ok(relations);
    }

    [HttpGet("my-trainee-history")]
    [Authorize(Roles = "coach,admin")]
    public async Task<ActionResult<IEnumerable<CoachTraineeRelationDto>>> GetMyTraineeHistory()
    {
        var userId = GetUserId();
        var relations = await _bll.CoachTraineeRelations.GetEndedRelationsForCoachAsync(userId);
        return Ok(relations);
    }

    [HttpGet("available-coaches")]
    public async Task<ActionResult<IEnumerable<AvailableCoachDto>>> GetAvailableCoaches()
    {
        var userId = GetUserId();
        var coaches = await _userManager.GetUsersInRoleAsync("coach");
        var coachInfos = coaches.Select(c => new CoachUserInfo
        {
            Id = c.Id,
            FirstName = c.FirstName,
            LastName = c.LastName,
            Email = c.Email ?? ""
        });

        var list = await _bll.CoachTraineeRelations.BuildAvailableCoachesAsync(userId, coachInfos);
        return Ok(list);
    }

    [HttpPost]
    public async Task<ActionResult<CoachTraineeRelationDto>> PostRelation([FromBody] CoachTraineeRelationDto dto)
    {
        var userId = GetUserId();

        var coach = await _userManager.FindByIdAsync(dto.CoachId.ToString());
        if (coach == null) return NotFound("Coach not found");

        var allRelations = await _uow.CoachTraineeRelations.AllAsync();
        var existing = allRelations.FirstOrDefault(r =>
            r.TraineeId == userId && r.CoachId == dto.CoachId
            && r.EndTime == null && r.DeleteTime == null);
        if (existing != null) return Conflict("Relation already exists");

        dto.TraineeId = userId;
        dto.StartTime = DateTime.UtcNow;
        dto.IsAccepted = false;
        var created = await _bll.CoachTraineeRelations.CreateAsync(dto);
        return Ok(created);
    }

    [HttpPost("{id}/accept")]
    [Authorize(Roles = "coach,admin")]
    public async Task<IActionResult> AcceptRelation(Guid id)
    {
        var userId = GetUserId();
        var relation = await _uow.CoachTraineeRelations.FindAsync(id, noTracking: false);
        if (relation == null || relation.CoachId != userId || relation.DeleteTime != null || relation.EndTime != null)
            return NotFound();

        relation.IsAccepted = true;
        _uow.CoachTraineeRelations.Update(relation);
        await _uow.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRelation(Guid id)
    {
        var userId = GetUserId();
        var relation = await _uow.CoachTraineeRelations.FindAsync(id, noTracking: false);
        if (relation == null || relation.DeleteTime != null) return NotFound();
        if (relation.TraineeId != userId && relation.CoachId != userId) return NotFound();

        relation.EndTime = DateTime.UtcNow;
        _uow.CoachTraineeRelations.Update(relation);
        await _uow.SaveChangesAsync();
        return NoContent();
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
