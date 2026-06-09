using App.Contracts.BLL;
using App.Contracts.BLL.Services;
using App.Contracts.DAL;

namespace App.BLL.Services;

public class AppBLL : IAppBLL
{
    private readonly IAppUOW _uow;

    private IExerciseService? _exercises;
    private IIngredientService? _ingredients;
    private IWorkoutService? _workouts;
    private IWorkoutPlanService? _workoutPlans;
    private IWorkoutEntryService? _workoutEntries;
    private IMealService? _meals;
    private IMealPlanService? _mealPlans;
    private IMealEntryService? _mealEntries;
    private IHealthEntryService? _healthEntries;
    private IGoalService? _goals;
    private IFeedbackService? _feedbacks;
    private ICoachTraineeRelationService? _coachTraineeRelations;

    public AppBLL(IAppUOW uow)
    {
        _uow = uow;
    }

    public IExerciseService Exercises =>
        _exercises ??= new ExerciseService(_uow);

    public IIngredientService Ingredients =>
        _ingredients ??= new IngredientService(_uow);

    public IWorkoutService Workouts =>
        _workouts ??= new WorkoutService(_uow);

    public IWorkoutPlanService WorkoutPlans =>
        _workoutPlans ??= new WorkoutPlanService(_uow);

    public IWorkoutEntryService WorkoutEntries =>
        _workoutEntries ??= new WorkoutEntryService(_uow);

    public IMealService Meals =>
        _meals ??= new MealService(_uow);

    public IMealPlanService MealPlans =>
        _mealPlans ??= new MealPlanService(_uow);

    public IMealEntryService MealEntries =>
        _mealEntries ??= new MealEntryService(_uow);

    public IHealthEntryService HealthEntries =>
        _healthEntries ??= new HealthEntryService(_uow);

    public IGoalService Goals =>
        _goals ??= new GoalService(_uow);

    public IFeedbackService Feedbacks =>
        _feedbacks ??= new FeedbackService(_uow);

    public ICoachTraineeRelationService CoachTraineeRelations =>
        _coachTraineeRelations ??= new CoachTraineeRelationService(_uow);
}
