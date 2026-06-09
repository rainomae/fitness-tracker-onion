namespace App.DTO.v1;

public class IngredientInMealDto
{
    public Guid Id { get; set; }
    public Guid IngredientId { get; set; }
    public string? IngredientName { get; set; }
    public decimal Amount { get; set; }
    public decimal Kcal_100g { get; set; }
    public decimal Protein_100g { get; set; }
    public decimal Fat_100g { get; set; }
    public decimal Carbs_100g { get; set; }
}

public class MealWithIngredientsDto
{
    public Guid Id { get; set; }
    public string MealName { get; set; } = default!;
    public string? MealDesc { get; set; }
    public string? MealNutritionDesc { get; set; }
    public Guid UserId { get; set; }
    public Guid? CoachId { get; set; }
    public List<IngredientInMealDto> Ingredients { get; set; } = new();
}

public class MealPlanWithMealsDto
{
    public Guid Id { get; set; }
    public string MealPlanName { get; set; } = default!;
    public string? MealPlanDesc { get; set; }
    public string? MealNutritionDesc { get; set; }
    public DateTime Since { get; set; }
    public DateTime? Until { get; set; }
    public int? DailyKcalTarget { get; set; }
    public int? DailyProteinTarget { get; set; }
    public Guid UserId { get; set; }
    public Guid? CoachId { get; set; }
    public List<MealWithIngredientsDto> Meals { get; set; } = new();
}

public class ExerciseInWorkoutDto
{
    public Guid Id { get; set; }
    public Guid ExerciseId { get; set; }
    public string? ExerciseName { get; set; }
    public string? ExerciseType { get; set; }
    public int Sets { get; set; }
    public int Reps { get; set; }
    public decimal Weight { get; set; }
    public string ValueUnit { get; set; } = "kg";
}

public class WorkoutWithExercisesDto
{
    public Guid Id { get; set; }
    public string WorkoutName { get; set; } = default!;
    public string? WorkoutDesc { get; set; }
    public string? WorkoutType { get; set; }
    public Guid UserId { get; set; }
    public Guid? CoachId { get; set; }
    public List<ExerciseInWorkoutDto> Exercises { get; set; } = new();
}

public class WorkoutPlanWithWorkoutsDto
{
    public Guid Id { get; set; }
    public string WorkoutPlanName { get; set; } = default!;
    public string? WorkoutPlanDesc { get; set; }
    public DateTime Since { get; set; }
    public DateTime? Until { get; set; }
    public Guid UserId { get; set; }
    public Guid? CoachId { get; set; }
    public List<WorkoutWithExercisesDto> Workouts { get; set; } = new();
}

public class CreateMealPlanRequestDto
{
    public Guid TraineeId { get; set; }
    public string PlanName { get; set; } = default!;
    public string? PlanDescription { get; set; }
    public string? NutritionNotes { get; set; }
    public DateTime Since { get; set; }
    public DateTime? Until { get; set; }
    public int? DailyKcalTarget { get; set; }
    public int? DailyProteinTarget { get; set; }
    public List<CreateMealInPlanDto> Meals { get; set; } = new();
}

public class CreateMealInPlanDto
{
    public string MealName { get; set; } = default!;
    public string? MealDesc { get; set; }
    public List<CreateIngredientInMealDto> Ingredients { get; set; } = new();
}

public class CreateIngredientInMealDto
{
    public Guid IngredientId { get; set; }
    public decimal Amount { get; set; }
}

public class CreateWorkoutPlanRequestDto
{
    public Guid TraineeId { get; set; }
    public string PlanName { get; set; } = default!;
    public string? PlanDescription { get; set; }
    public DateTime Since { get; set; }
    public DateTime? Until { get; set; }
    public List<CreateWorkoutInPlanDto> Workouts { get; set; } = new();
}

public class CreateWorkoutInPlanDto
{
    public string WorkoutName { get; set; } = default!;
    public string? WorkoutDesc { get; set; }
    public List<CreateExerciseInWorkoutDto> Exercises { get; set; } = new();
}

public class CreateExerciseInWorkoutDto
{
    public Guid ExerciseId { get; set; }
    public int Sets { get; set; }
    public int Reps { get; set; }
    public decimal Weight { get; set; }
}

public class TraineeOverviewDto
{
    public Guid TraineeId { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public List<WorkoutEntryDto> RecentWorkouts { get; set; } = new();
    public List<HealthEntryDto> RecentHealth { get; set; } = new();
    public List<GoalDto> OpenGoals { get; set; } = new();
    public List<WorkoutPlanDto> WorkoutPlans { get; set; } = new();
    public List<MealPlanDto> MealPlans { get; set; } = new();
}

public class CreateMealRequestDto
{
    public string MealName { get; set; } = default!;
    public string? MealDesc { get; set; }
    public List<CreateIngredientInMealDto> Ingredients { get; set; } = new();
}

public class LogMealEntryRequestDto
{
    public Guid? MealId { get; set; }
    public string? CustomMealName { get; set; }
    public DateTime MealEntryDate { get; set; }
    public List<CreateIngredientInMealDto>? Ingredients { get; set; }
}
