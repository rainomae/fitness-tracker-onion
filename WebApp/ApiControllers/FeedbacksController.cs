using System.Security.Claims;
using App.Contracts.BLL;
using App.Contracts.DAL;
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
public class FeedbacksController : ControllerBase
{
    private readonly IAppBLL _bll;

    public FeedbacksController(IAppBLL bll)
    {
        _bll = bll;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FeedbackDto>>> GetMyFeedbacks()
    {
        var userId = GetUserId();
        var items = await _bll.Feedbacks.GetAllForUserAsync(userId);
        return Ok(items.OrderByDescending(f => f.FeedbackTime));
    }

    [HttpPost]
    [Authorize(Roles = "coach,admin")]
    public async Task<ActionResult<FeedbackDto>> PostFeedback([FromBody] FeedbackDto dto)
    {
        var coachId = GetUserId();

        var trainees = await _bll.CoachTraineeRelations.GetTraineesForCoachAsync(coachId);
        var hasRelation = trainees.Any(r => r.TraineeId == dto.UserId && r.EndTime == null && r.IsAccepted);
        if (!hasRelation) return Forbid();

        dto.CoachId = coachId;
        dto.FeedbackTime = DateTime.UtcNow;
        var created = await _bll.Feedbacks.CreateAsync(dto);
        return Ok(created);
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
