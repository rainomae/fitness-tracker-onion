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
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class DashboardController : ControllerBase
{
    private readonly IAppBLL _bll;
    private readonly UserManager<AppUser> _userManager;

    public DashboardController(IAppBLL bll, UserManager<AppUser> userManager)
    {
        _bll = bll;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardDto>> Get()
    {
        var userId = GetUserId();
        var today = DateTime.UtcNow.Date;
        var now = DateTime.UtcNow;
        var dto = new DashboardDto();

        var summary = await _bll.HealthEntries.GetSummaryForUserAsync(userId);
        dto.CurrentWeightKg = summary.CurrentWeightKg;
        dto.LastSleepHours = summary.LastSleepHours;
        dto.LastRestingHeartRate = summary.LastRestingHeartRate;

        var todayNutrition = await _bll.MealEntries.GetNutritionForDateAsync(userId, today);
        dto.TodayCalories = todayNutrition.Calories;
        dto.TodayProtein = todayNutrition.Protein;

        var workoutPlan = await _bll.WorkoutPlans.GetActiveForUserAsync(userId);
        if (workoutPlan != null)
        {
            dto.ActiveTrainingPlanName = workoutPlan.WorkoutPlanName;
            dto.ActiveTrainingPlanDesc = workoutPlan.WorkoutPlanDesc;
            dto.ActiveTrainingPlanUntil = workoutPlan.Until;
            if (workoutPlan.CoachId != null)
            {
                var coach = await _userManager.FindByIdAsync(workoutPlan.CoachId.ToString()!);
                dto.ActiveTrainingPlanCoach = coach != null ? $"{coach.FirstName} {coach.LastName}" : null;
            }
        }

        var mealPlan = await _bll.MealPlans.GetActiveForUserAsync(userId);
        if (mealPlan != null)
        {
            dto.ActiveMealPlanName = mealPlan.MealPlanName;
            dto.ActiveMealPlanDesc = mealPlan.MealPlanDesc;
            dto.ActiveMealPlanUntil = mealPlan.Until;
            dto.DailyCalorieTarget = mealPlan.DailyKcalTarget;
            dto.DailyProteinTarget = mealPlan.DailyProteinTarget;
            if (mealPlan.CoachId != null)
            {
                var coach = await _userManager.FindByIdAsync(mealPlan.CoachId.ToString()!);
                dto.ActiveMealPlanCoach = coach != null ? $"{coach.FirstName} {coach.LastName}" : null;
            }
        }

        // Weight goal
        var allGoals = await _bll.Goals.GetAllForUserAsync(userId);
        var weightGoal = allGoals.FirstOrDefault(g => !g.IsCompleted && g.GoalType == "weight");
        dto.WeightGoalKg = weightGoal?.GoalTargetAmount;

        return dto;
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
