using App.Contracts.BLL.Services;

namespace App.Contracts.BLL;

public interface IAppBLL
{
    IExerciseService Exercises { get; }
    IIngredientService Ingredients { get; }
    IWorkoutService Workouts { get; }
    IWorkoutPlanService WorkoutPlans { get; }
    IWorkoutEntryService WorkoutEntries { get; }
    IMealService Meals { get; }
    IMealPlanService MealPlans { get; }
    IMealEntryService MealEntries { get; }
    IHealthEntryService HealthEntries { get; }
    IGoalService Goals { get; }
    IFeedbackService Feedbacks { get; }
    ICoachTraineeRelationService CoachTraineeRelations { get; }
}
