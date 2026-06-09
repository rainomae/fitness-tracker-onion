using App.Contracts.DAL;
using App.Contracts.DAL.Repositories;
using App.DAL.EF.Repositories;

namespace App.DAL.EF;

public class AppUOW : IAppUOW
{
    private readonly AppDbContext _ctx;

    private IExerciseRepository? _exercises;
    private IIngredientRepository? _ingredients;
    private IWorkoutRepository? _workouts;
    private IExerciseInWorkoutRepository? _exercisesInWorkouts;
    private IWorkoutPlanRepository? _workoutPlans;
    private IWorkoutPlanAndConfRelationRepository? _workoutPlanConfRelations;
    private IWorkoutEntryRepository? _workoutEntries;
    private IWorkoutEntrySetRepository? _workoutEntrySets;
    private IWorkoutPlanAndGoalRelationRepository? _workoutPlanGoalRelations;
    private IMealRepository? _meals;
    private IIngredientInMealRepository? _ingredientsInMeals;
    private IMealPlanRepository? _mealPlans;
    private IMealEntryRepository? _mealEntries;
    private IMealPlanAndGoalRelationRepository? _mealPlanGoalRelations;
    private IHealthEntryRepository? _healthEntries;
    private IGoalRepository? _goals;
    private IFeedbackRepository? _feedbacks;
    private ICoachTraineeRelationRepository? _coachTraineeRelations;
    private IRefreshTokenRepository? _refreshTokens;

    public AppUOW(AppDbContext ctx)
    {
        _ctx = ctx;
    }

    public IExerciseRepository Exercises =>
        _exercises ??= new ExerciseRepository(_ctx);

    public IIngredientRepository Ingredients =>
        _ingredients ??= new IngredientRepository(_ctx);

    public IWorkoutRepository Workouts =>
        _workouts ??= new WorkoutRepository(_ctx);

    public IExerciseInWorkoutRepository ExercisesInWorkouts =>
        _exercisesInWorkouts ??= new ExerciseInWorkoutRepository(_ctx);

    public IWorkoutPlanRepository WorkoutPlans =>
        _workoutPlans ??= new WorkoutPlanRepository(_ctx);

    public IWorkoutPlanAndConfRelationRepository WorkoutPlanConfRelations =>
        _workoutPlanConfRelations ??= new WorkoutPlanAndConfRelationRepository(_ctx);

    public IWorkoutEntryRepository WorkoutEntries =>
        _workoutEntries ??= new WorkoutEntryRepository(_ctx);

    public IWorkoutEntrySetRepository WorkoutEntrySets =>
        _workoutEntrySets ??= new WorkoutEntrySetRepository(_ctx);

    public IWorkoutPlanAndGoalRelationRepository WorkoutPlanGoalRelations =>
        _workoutPlanGoalRelations ??= new WorkoutPlanAndGoalRelationRepository(_ctx);

    public IMealRepository Meals =>
        _meals ??= new MealRepository(_ctx);

    public IIngredientInMealRepository IngredientsInMeals =>
        _ingredientsInMeals ??= new IngredientInMealRepository(_ctx);

    public IMealPlanRepository MealPlans =>
        _mealPlans ??= new MealPlanRepository(_ctx);

    public IMealEntryRepository MealEntries =>
        _mealEntries ??= new MealEntryRepository(_ctx);

    public IMealPlanAndGoalRelationRepository MealPlanGoalRelations =>
        _mealPlanGoalRelations ??= new MealPlanAndGoalRelationRepository(_ctx);

    public IHealthEntryRepository HealthEntries =>
        _healthEntries ??= new HealthEntryRepository(_ctx);

    public IGoalRepository Goals =>
        _goals ??= new GoalRepository(_ctx);

    public IFeedbackRepository Feedbacks =>
        _feedbacks ??= new FeedbackRepository(_ctx);

    public ICoachTraineeRelationRepository CoachTraineeRelations =>
        _coachTraineeRelations ??= new CoachTraineeRelationRepository(_ctx);

    public IRefreshTokenRepository RefreshTokens =>
        _refreshTokens ??= new RefreshTokenRepository(_ctx);

    public async Task<int> SaveChangesAsync()
    {
        return await _ctx.SaveChangesAsync();
    }
}
