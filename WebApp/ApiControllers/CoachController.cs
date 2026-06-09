using System.Security.Claims;
using App.Contracts.BLL;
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
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "coach,admin")]
public class CoachController : ControllerBase
{
    private readonly IAppBLL _bll;
    private readonly UserManager<AppUser> _userManager;

    public CoachController(IAppBLL bll, UserManager<AppUser> userManager)
    {
        _bll = bll;
        _userManager = userManager;
    }

    [HttpGet("trainees/{traineeId}/overview")]
    public async Task<ActionResult<TraineeOverviewDto>> GetTraineeOverview(Guid traineeId)
    {
        var coachId = GetUserId();

        var trainees = await _bll.CoachTraineeRelations.GetTraineesForCoachAsync(coachId);
        var relation = trainees.FirstOrDefault(r =>
            r.TraineeId == traineeId && r.IsAccepted && r.EndTime == null);
        if (relation == null) return Forbid();

        var trainee = await _userManager.FindByIdAsync(traineeId.ToString());
        if (trainee == null) return NotFound();

        var allWorkoutEntries = await _bll.WorkoutEntries.GetAllForUserAsync(traineeId);
        var recentWorkouts = allWorkoutEntries
            .OrderByDescending(we => we.Since)
            .Take(5)
            .ToList();

        var allHealthEntries = await _bll.HealthEntries.GetAllForUserAsync(traineeId);
        var recentHealth = allHealthEntries
            .OrderByDescending(h => h.Since)
            .Take(7)
            .ToList();

        var allGoals = await _bll.Goals.GetAllForUserAsync(traineeId);
        var openGoals = allGoals
            .Where(g => !g.IsCompleted)
            .ToList();

        var allWorkoutPlans = await _bll.WorkoutPlans.GetAllForUserAsync(traineeId);
        var workoutPlans = allWorkoutPlans
            .Where(wp => wp.CoachId == coachId)
            .OrderByDescending(wp => wp.Since)
            .ToList();

        var allMealPlans = await _bll.MealPlans.GetAllForUserAsync(traineeId);
        var mealPlans = allMealPlans
            .Where(mp => mp.CoachId == coachId)
            .OrderByDescending(mp => mp.Since)
            .ToList();

        return Ok(new TraineeOverviewDto
        {
            TraineeId = traineeId,
            FirstName = trainee.FirstName,
            LastName = trainee.LastName,
            Email = trainee.Email ?? "",
            RecentWorkouts = recentWorkouts,
            RecentHealth = recentHealth,
            OpenGoals = openGoals,
            WorkoutPlans = workoutPlans,
            MealPlans = mealPlans
        });
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
