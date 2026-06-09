using System.Security.Claims;
using App.Contracts.BLL;
using App.Domain.Identity;
using App.DTO.v1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[Authorize(Roles = "coach,admin")]
public class CoachViewController : Controller
{
    private readonly IAppBLL _bll;
    private readonly UserManager<AppUser> _userManager;

    public CoachViewController(IAppBLL bll, UserManager<AppUser> userManager)
    {
        _bll = bll;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var coachId = GetUserId();
        var relations = (await _bll.CoachTraineeRelations.GetCoachRelationsAsync(coachId)).ToList();
        var pastTrainees = (await _bll.CoachTraineeRelations.GetEndedRelationsForCoachAsync(coachId)).ToList();

        ViewBag.PendingRequests = relations.Where(r => !r.IsAccepted).ToList();
        ViewBag.AcceptedRelations = relations.Where(r => r.IsAccepted).ToList();
        ViewBag.PastTrainees = pastTrainees;

        return View(relations);
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> AcceptRequest([FromQuery] Guid relationId)
    {
        var coachId = GetUserId();
        var ok = await _bll.CoachTraineeRelations.AcceptByCoachAsync(relationId, coachId);
        if (!ok) return NotFound();
        return Ok();
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> DeclineRequest([FromQuery] Guid relationId)
    {
        var coachId = GetUserId();
        var ok = await _bll.CoachTraineeRelations.DeclineByCoachAsync(relationId, coachId);
        if (!ok) return NotFound();
        return Ok();
    }

    public async Task<IActionResult> TraineeDetail(Guid traineeId)
    {
        var coachId = GetUserId();
        if (!await _bll.CoachTraineeRelations.IsActiveCoachOfAsync(coachId, traineeId)) return Forbid();

        var trainee = await _userManager.FindByIdAsync(traineeId.ToString());
        if (trainee == null) return NotFound();

        var allWorkouts = (await _bll.WorkoutEntries.GetAllForUserAsync(traineeId))
            .OrderByDescending(w => w.Since)
            .Take(5)
            .ToList();
        var allHealth = (await _bll.HealthEntries.GetAllForUserAsync(traineeId))
            .OrderByDescending(h => h.Since)
            .Take(7)
            .ToList();
        var goals = (await _bll.Goals.GetAllForUserAsync(traineeId))
            .Where(g => !g.IsCompleted)
            .ToList();
        var workoutPlans = (await _bll.WorkoutPlans.GetForCoachAndTraineeAsync(coachId, traineeId)).ToList();
        var mealPlans = (await _bll.MealPlans.GetForCoachAndTraineeAsync(coachId, traineeId)).ToList();

        ViewBag.Trainee = trainee;
        ViewBag.RecentWorkouts = allWorkouts;
        ViewBag.RecentHealth = allHealth;
        ViewBag.Goals = goals;
        ViewBag.WorkoutPlans = workoutPlans;
        ViewBag.MealPlans = mealPlans;

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddFeedback(Guid traineeId, Guid? workoutEntryId, Guid? healthEntryId, string content)
    {
        var coachId = GetUserId();
        await _bll.Feedbacks.AddCoachFeedbackAsync(coachId, traineeId, workoutEntryId, healthEntryId, content);
        return RedirectToAction(nameof(TraineeDetail), new { traineeId });
    }

    [HttpGet]
    public async Task<IActionResult> CreatePlan(Guid traineeId)
    {
        var coachId = GetUserId();
        if (!await _bll.CoachTraineeRelations.IsActiveCoachOfAsync(coachId, traineeId)) return Forbid();

        var trainee = await _userManager.FindByIdAsync(traineeId.ToString());
        if (trainee == null) return NotFound();

        return View(new CreateWorkoutPlanViewModel { TraineeId = traineeId, Trainee = trainee });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePlan(CreateWorkoutPlanViewModel vm)
    {
        var coachId = GetUserId();
        if (!ModelState.IsValid)
        {
            vm.Trainee = await _userManager.FindByIdAsync(vm.TraineeId.ToString());
            return View(vm);
        }

        var request = MapToWorkoutPlanRequest(vm);
        var planId = await _bll.WorkoutPlans.CreateForTraineeAsync(coachId, request);
        if (planId == null) return Forbid();

        return RedirectToAction(nameof(TraineeDetail), new { traineeId = vm.TraineeId });
    }

    [HttpGet]
    public async Task<IActionResult> CreateMealPlan(Guid traineeId)
    {
        var coachId = GetUserId();
        if (!await _bll.CoachTraineeRelations.IsActiveCoachOfAsync(coachId, traineeId)) return Forbid();

        var trainee = await _userManager.FindByIdAsync(traineeId.ToString());
        if (trainee == null) return NotFound();

        return View(new CreateMealPlanViewModel { TraineeId = traineeId, Trainee = trainee });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMealPlan(CreateMealPlanViewModel vm)
    {
        var coachId = GetUserId();
        if (!ModelState.IsValid)
        {
            vm.Trainee = await _userManager.FindByIdAsync(vm.TraineeId.ToString());
            return View(vm);
        }

        var request = MapToMealPlanRequest(vm);
        var planId = await _bll.MealPlans.CreateForTraineeAsync(coachId, request);
        if (planId == null) return Forbid();

        return RedirectToAction(nameof(TraineeDetail), new { traineeId = vm.TraineeId });
    }

    // --- Workout Plan CRUD ---

    [HttpGet]
    public async Task<IActionResult> ViewWorkoutPlan(Guid id)
    {
        var coachId = GetUserId();
        var dto = await _bll.WorkoutPlans.GetPlanForCoachAsync(id, coachId);
        if (dto == null) return NotFound();

        var trainee = await _userManager.FindByIdAsync(dto.UserId.ToString());
        ViewBag.Plan = dto;
        ViewBag.Workouts = dto.Workouts;
        ViewBag.Trainee = trainee;
        return View();
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> DeleteWorkoutPlan([FromQuery] Guid id)
    {
        var coachId = GetUserId();
        var ok = await _bll.WorkoutPlans.DeleteForCoachAsync(id, coachId);
        if (!ok) return NotFound();
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> EditWorkoutPlan(Guid id)
    {
        var coachId = GetUserId();
        var dto = await _bll.WorkoutPlans.GetPlanForCoachAsync(id, coachId);
        if (dto == null) return NotFound();

        var vm = new CreateWorkoutPlanViewModel
        {
            TraineeId = dto.UserId,
            PlanName = dto.WorkoutPlanName,
            PlanDescription = dto.WorkoutPlanDesc,
            Since = dto.Since.ToLocalTime(),
            Until = dto.Until?.ToLocalTime(),
            Trainee = await _userManager.FindByIdAsync(dto.UserId.ToString()),
            Workouts = dto.Workouts.Select(w => new CreateWorkoutInPlanViewModel
            {
                WorkoutName = w.WorkoutName,
                WorkoutDesc = w.WorkoutDesc,
                Exercises = w.Exercises.Select(e => new CreateExerciseInWorkoutViewModel
                {
                    ExerciseId = e.ExerciseId,
                    ExerciseName = e.ExerciseName ?? "",
                    Sets = e.Sets,
                    Reps = e.Reps,
                    Weight = e.Weight
                }).ToList()
            }).ToList()
        };

        ViewBag.PlanId = id;
        return View("CreatePlan", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditWorkoutPlan(Guid planId, CreateWorkoutPlanViewModel vm)
    {
        var coachId = GetUserId();
        if (!ModelState.IsValid)
        {
            vm.Trainee = await _userManager.FindByIdAsync(vm.TraineeId.ToString());
            ViewBag.PlanId = planId;
            return View("CreatePlan", vm);
        }

        var request = MapToWorkoutPlanRequest(vm);
        var ok = await _bll.WorkoutPlans.UpdateForCoachAsync(coachId, planId, request);
        if (!ok) return NotFound();

        return RedirectToAction(nameof(TraineeDetail), new { traineeId = vm.TraineeId });
    }

    // --- Meal Plan CRUD ---

    [HttpGet]
    public async Task<IActionResult> ViewMealPlan(Guid id)
    {
        var coachId = GetUserId();
        var dto = await _bll.MealPlans.GetPlanForCoachAsync(id, coachId);
        if (dto == null) return NotFound();

        var trainee = await _userManager.FindByIdAsync(dto.UserId.ToString());
        ViewBag.Plan = dto;
        ViewBag.Meals = dto.Meals;
        ViewBag.Trainee = trainee;
        return View();
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> DeleteMealPlan([FromQuery] Guid id)
    {
        var coachId = GetUserId();
        var ok = await _bll.MealPlans.DeleteForCoachAsync(id, coachId);
        if (!ok) return NotFound();
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> EditMealPlan(Guid id)
    {
        var coachId = GetUserId();
        var dto = await _bll.MealPlans.GetPlanForCoachAsync(id, coachId);
        if (dto == null) return NotFound();

        var vm = new CreateMealPlanViewModel
        {
            TraineeId = dto.UserId,
            PlanName = dto.MealPlanName,
            PlanDescription = dto.MealPlanDesc,
            NutritionNotes = dto.MealNutritionDesc,
            Since = dto.Since.ToLocalTime(),
            Until = dto.Until?.ToLocalTime(),
            DailyKcalTarget = dto.DailyKcalTarget,
            DailyProteinTarget = dto.DailyProteinTarget,
            Trainee = await _userManager.FindByIdAsync(dto.UserId.ToString()),
            Meals = dto.Meals.Select(m => new CreateMealInPlanViewModel
            {
                MealName = m.MealName,
                MealDesc = m.MealDesc,
                Ingredients = m.Ingredients.Select(i => new CreateIngredientInMealViewModel
                {
                    IngredientId = i.IngredientId,
                    IngredientName = i.IngredientName ?? "",
                    Amount = i.Amount
                }).ToList()
            }).ToList()
        };

        ViewBag.PlanId = id;
        return View("CreateMealPlan", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditMealPlan(Guid planId, CreateMealPlanViewModel vm)
    {
        var coachId = GetUserId();
        if (!ModelState.IsValid)
        {
            vm.Trainee = await _userManager.FindByIdAsync(vm.TraineeId.ToString());
            ViewBag.PlanId = planId;
            return View("CreateMealPlan", vm);
        }

        var request = MapToMealPlanRequest(vm);
        var ok = await _bll.MealPlans.UpdateForCoachAsync(coachId, planId, request);
        if (!ok) return NotFound();

        return RedirectToAction(nameof(TraineeDetail), new { traineeId = vm.TraineeId });
    }

    [HttpGet]
    public async Task<JsonResult> GetAllIngredients()
    {
        var library = await _bll.Ingredients.GetLibraryAsync();
        return Json(library.Select(i => new
        {
            id = i.Id,
            name = i.Name,
            kcal = i.Kcal_100g,
            protein = i.Protein_100g
        }));
    }

    [HttpGet]
    public IActionResult CreateExercise() => View(new CoachExerciseFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateExercise(CoachExerciseFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        await _bll.Exercises.CreateAsync(new ExerciseDto
        {
            ExerciseName = vm.NameEn,
            ExerciseType = vm.ExerciseType,
            ExerciseDesc = vm.DescEn
        });

        TempData["ToastMessage"] = "Exercise added to library";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<JsonResult> GetAllExercises()
    {
        var library = await _bll.Exercises.GetLibraryAsync();
        return Json(library.Select(e => new
        {
            id = e.Id,
            name = e.Name,
            type = e.Type
        }));
    }

    private static CreateWorkoutPlanRequestDto MapToWorkoutPlanRequest(CreateWorkoutPlanViewModel vm) => new()
    {
        TraineeId = vm.TraineeId,
        PlanName = vm.PlanName,
        PlanDescription = vm.PlanDescription,
        Since = vm.Since.ToUniversalTime(),
        Until = vm.Until?.ToUniversalTime(),
        Workouts = vm.Workouts.Select(w => new CreateWorkoutInPlanDto
        {
            WorkoutName = w.WorkoutName,
            WorkoutDesc = w.WorkoutDesc,
            Exercises = w.Exercises.Select(e => new CreateExerciseInWorkoutDto
            {
                ExerciseId = e.ExerciseId,
                Sets = e.Sets,
                Reps = e.Reps,
                Weight = e.Weight
            }).ToList()
        }).ToList()
    };

    private static CreateMealPlanRequestDto MapToMealPlanRequest(CreateMealPlanViewModel vm) => new()
    {
        TraineeId = vm.TraineeId,
        PlanName = vm.PlanName,
        PlanDescription = vm.PlanDescription,
        NutritionNotes = vm.NutritionNotes,
        Since = vm.Since.ToUniversalTime(),
        Until = vm.Until?.ToUniversalTime(),
        DailyKcalTarget = vm.DailyKcalTarget,
        DailyProteinTarget = vm.DailyProteinTarget,
        Meals = vm.Meals.Select(m => new CreateMealInPlanDto
        {
            MealName = m.MealName,
            MealDesc = m.MealDesc,
            Ingredients = m.Ingredients.Select(i => new CreateIngredientInMealDto
            {
                IngredientId = i.IngredientId,
                Amount = i.Amount
            }).ToList()
        }).ToList()
    };

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
