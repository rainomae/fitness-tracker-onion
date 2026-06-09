using System.Diagnostics;
using System.Security.Claims;
using App.Contracts.BLL;
using App.Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using WebApp.ViewModels;

namespace WebApp.Controllers;

public class HomeController : Controller
{
    private readonly IAppBLL _bll;
    private readonly UserManager<AppUser> _userManager;

    public HomeController(IAppBLL bll, UserManager<AppUser> userManager)
    {
        _bll = bll;
        _userManager = userManager;
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        var now = DateTime.UtcNow;
        var today = now.Date;

        var vm = new DashboardViewModel();

        var summary = await _bll.HealthEntries.GetSummaryForUserAsync(userId);
        vm.CurrentWeightKg = summary.CurrentWeightKg;
        vm.LastSleepHours = summary.LastSleepHours;
        vm.LastRestingHeartRate = summary.LastRestingHeartRate;

        var todayNutrition = await _bll.MealEntries.GetNutritionForDateAsync(userId, today);
        vm.TodayCalories = todayNutrition.Calories;
        vm.TodayProtein = todayNutrition.Protein;

        var workoutPlan = await _bll.WorkoutPlans.GetActiveForUserAsync(userId);
        if (workoutPlan != null)
        {
            vm.ActiveTrainingPlanName = workoutPlan.WorkoutPlanName;
            vm.ActiveTrainingPlanDesc = workoutPlan.WorkoutPlanDesc;
            vm.ActiveTrainingPlanUntil = workoutPlan.Until;
            if (workoutPlan.CoachId != null)
            {
                var coach = await _userManager.FindByIdAsync(workoutPlan.CoachId.ToString()!);
                vm.ActiveTrainingPlanCoach = coach != null ? $"{coach.FirstName} {coach.LastName}" : null;
            }
        }

        var mealPlan = await _bll.MealPlans.GetActiveForUserAsync(userId);
        if (mealPlan != null)
        {
            vm.ActiveMealPlanName = mealPlan.MealPlanName;
            vm.ActiveMealPlanDesc = mealPlan.MealPlanDesc;
            vm.ActiveMealPlanUntil = mealPlan.Until;
            vm.DailyCalorieTarget = mealPlan.DailyKcalTarget;
            vm.DailyProteinTarget = mealPlan.DailyProteinTarget;
            if (mealPlan.CoachId != null)
            {
                var coach = await _userManager.FindByIdAsync(mealPlan.CoachId.ToString()!);
                vm.ActiveMealPlanCoach = coach != null ? $"{coach.FirstName} {coach.LastName}" : null;
            }
        }

        var weightGoal = (await _bll.Goals.GetAllForUserAsync(userId))
            .FirstOrDefault(g => !g.IsCompleted && g.GoalType == "weight");
        vm.WeightGoalKg = weightGoal?.GoalTargetAmount;

        return View(vm);
    }

    public IActionResult SetLanguage(string culture, string returnUrl)
    {
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
        );
        return LocalRedirect(returnUrl);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
