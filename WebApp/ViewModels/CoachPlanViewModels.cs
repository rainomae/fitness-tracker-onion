using System.ComponentModel.DataAnnotations;
using App.Domain;
using App.Domain.Identity;

namespace WebApp.ViewModels;

public class CoachExerciseFormViewModel
{
    [Required, MaxLength(256)]
    public string NameEn { get; set; } = default!;

    [MaxLength(256)]
    public string? NameEt { get; set; }

    [MaxLength(64)]
    public string? ExerciseType { get; set; }

    [MaxLength(1024)]
    public string? DescEn { get; set; }
}

public class CreateWorkoutPlanViewModel
{
    [Required]
    public Guid TraineeId { get; set; }

    [Required]
    [Display(Name = "Plan Name")]
    public string PlanName { get; set; } = "";

    public string? PlanDescription { get; set; }

    [Required]
    [Display(Name = "Start Date")]
    public DateTime Since { get; set; } = DateTime.Today;

    [Display(Name = "End Date")]
    public DateTime? Until { get; set; }

    public List<CreateWorkoutInPlanViewModel> Workouts { get; set; } = new();

    // For display
    public AppUser? Trainee { get; set; }
}

public class CreateWorkoutInPlanViewModel
{
    [Required]
    public string WorkoutName { get; set; } = "";

    public string? WorkoutDesc { get; set; }

    public List<CreateExerciseInWorkoutViewModel> Exercises { get; set; } = new();
}

public class CreateExerciseInWorkoutViewModel
{
    public Guid ExerciseId { get; set; }
    public string ExerciseName { get; set; } = "";
    public int Sets { get; set; } = 3;
    public int Reps { get; set; } = 10;
    public decimal Weight { get; set; }
}

public class CreateMealPlanViewModel
{
    [Required]
    public Guid TraineeId { get; set; }

    [Required]
    [Display(Name = "Plan Name")]
    public string PlanName { get; set; } = "";

    public string? PlanDescription { get; set; }
    public string? NutritionNotes { get; set; }

    [Required]
    [Display(Name = "Start Date")]
    public DateTime Since { get; set; } = DateTime.Today;

    [Display(Name = "End Date")]
    public DateTime? Until { get; set; }

    public int? DailyKcalTarget { get; set; }
    public int? DailyProteinTarget { get; set; }

    public List<CreateMealInPlanViewModel> Meals { get; set; } = new();

    // For display
    public AppUser? Trainee { get; set; }
}

public class CreateMealInPlanViewModel
{
    [Required]
    public string MealName { get; set; } = "";

    public string? MealDesc { get; set; }

    public List<CreateIngredientInMealViewModel> Ingredients { get; set; } = new();
}

public class CreateIngredientInMealViewModel
{
    public Guid IngredientId { get; set; }
    public string IngredientName { get; set; } = "";
    public decimal Amount { get; set; } = 100; // grams
}
