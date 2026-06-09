namespace WebApp.ViewModels;

public class DashboardViewModel
{
    public decimal? CurrentWeightKg { get; set; }
    public decimal? WeightGoalKg { get; set; }
    public decimal TodayCalories { get; set; }
    public int? DailyCalorieTarget { get; set; }
    public decimal TodayProtein { get; set; }
    public int? DailyProteinTarget { get; set; }
    public decimal? LastSleepHours { get; set; }
    public int? LastRestingHeartRate { get; set; }

    public string? ActiveTrainingPlanName { get; set; }
    public string? ActiveTrainingPlanDesc { get; set; }
    public string? ActiveTrainingPlanCoach { get; set; }
    public DateTime? ActiveTrainingPlanUntil { get; set; }

    public string? ActiveMealPlanName { get; set; }
    public string? ActiveMealPlanDesc { get; set; }
    public string? ActiveMealPlanCoach { get; set; }
    public DateTime? ActiveMealPlanUntil { get; set; }
}
