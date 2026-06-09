using App.Contracts.DAL.Repositories;
using Base.Contracts;

namespace App.Contracts.DAL;

public interface IAppUOW : IUOW
{
    IExerciseRepository Exercises { get; }
    IIngredientRepository Ingredients { get; }
    IWorkoutRepository Workouts { get; }
    IExerciseInWorkoutRepository ExercisesInWorkouts { get; }
    IWorkoutPlanRepository WorkoutPlans { get; }
    IWorkoutPlanAndConfRelationRepository WorkoutPlanConfRelations { get; }
    IWorkoutEntryRepository WorkoutEntries { get; }
    IWorkoutEntrySetRepository WorkoutEntrySets { get; }
    IWorkoutPlanAndGoalRelationRepository WorkoutPlanGoalRelations { get; }
    IMealRepository Meals { get; }
    IIngredientInMealRepository IngredientsInMeals { get; }
    IMealPlanRepository MealPlans { get; }
    IMealEntryRepository MealEntries { get; }
    IMealPlanAndGoalRelationRepository MealPlanGoalRelations { get; }
    IHealthEntryRepository HealthEntries { get; }
    IGoalRepository Goals { get; }
    IFeedbackRepository Feedbacks { get; }
    ICoachTraineeRelationRepository CoachTraineeRelations { get; }
    IRefreshTokenRepository RefreshTokens { get; }
}
