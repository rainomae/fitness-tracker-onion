using System.Security.Claims;
using App.Contracts.BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[Authorize]
public class WorkoutsController : Controller
{
    private readonly IAppBLL _bll;

    public WorkoutsController(IAppBLL bll)
    {
        _bll = bll;
    }

    public async Task<IActionResult> Index(string? tab, string? search, string? dateFrom, string? dateTo, string? exerciseType)
    {
        var userId = GetUserId();
        var vm = new WorkoutIndexViewModel
        {
            ActiveTab = tab ?? "plan",
            Search = search,
            DateFrom = dateFrom,
            DateTo = dateTo,
            ExerciseTypeFilter = exerciseType
        };

        vm.ActivePlans = (await _bll.WorkoutPlans.GetPlansWithWorkoutsForUserAsync(userId)).ToList();

        DateTime? from = DateTime.TryParse(dateFrom, out var f) ? f.ToUniversalTime() : null;
        DateTime? to = DateTime.TryParse(dateTo, out var t) ? t.ToUniversalTime().AddDays(1) : null;
        vm.RecentEntries = (await _bll.WorkoutEntries.GetEntriesWithSetsForUserAsync(userId, search, from, to)).ToList();

        vm.Exercises = (await _bll.Exercises.GetAllAsync())
            .OrderBy(e => e.ExerciseType)
            .ToList();
        vm.ExerciseTypes = vm.Exercises
            .Select(e => e.ExerciseType ?? "Other")
            .Distinct()
            .OrderBy(x => x)
            .ToList();

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> LogWorkout()
    {
        var userId = GetUserId();
        var vm = new LogWorkoutViewModel
        {
            AvailableWorkouts = (await _bll.Workouts.GetAllForUserAsync(userId)).ToList(),
            RecentWorkouts = (await _bll.WorkoutEntries.GetRecentWorkoutItemsForUserAsync(userId, 5)).ToList()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LogWorkout(LogWorkoutViewModel vm)
    {
        if (!vm.Sets.Any(s => s.ExerciseId != Guid.Empty))
            ModelState.AddModelError("", "Add at least one exercise.");

        var userId = GetUserId();
        if (!ModelState.IsValid)
        {
            vm.AvailableWorkouts = (await _bll.Workouts.GetAllForUserAsync(userId)).ToList();
            return View(vm);
        }

        var sets = vm.Sets
            .Where(s => s.ExerciseId != Guid.Empty)
            .Select(s => (s.ExerciseId, s.Sets, s.Reps, s.Weight))
            .ToList();

        await _bll.WorkoutEntries.LogWorkoutAsync(userId, vm.WorkoutName ?? "", sets, vm.Since.ToUniversalTime(), vm.Notes);

        TempData["ToastMessage"] = "Workout logged successfully";
        return RedirectToAction(nameof(Index), new { tab = "history" });
    }

    [HttpGet]
    public async Task<IActionResult> EditWorkoutEntry(Guid id)
    {
        var userId = GetUserId();
        var data = await _bll.WorkoutEntries.GetEntryEditDataAsync(id, userId);
        if (data == null) return NotFound();

        var vm = new LogWorkoutViewModel
        {
            EntryId = id,
            WorkoutId = data.WorkoutId,
            WorkoutName = data.WorkoutName,
            Since = data.Since.ToLocalTime(),
            Notes = data.Notes,
            Sets = data.Sets.Select(s => new LogWorkoutSetViewModel
            {
                ExerciseId = s.ExerciseId,
                ExerciseName = s.ExerciseName ?? "",
                Sets = s.Sets,
                Reps = s.Reps,
                Weight = s.Weight
            }).ToList(),
            AvailableWorkouts = (await _bll.Workouts.GetAllForUserAsync(userId)).ToList()
        };
        return View("LogWorkout", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditWorkoutEntry(LogWorkoutViewModel vm)
    {
        if (!vm.EntryId.HasValue) return BadRequest();
        var userId = GetUserId();

        if (!vm.Sets.Any(s => s.ExerciseId != Guid.Empty))
            ModelState.AddModelError("", "Add at least one exercise.");

        if (!ModelState.IsValid)
        {
            vm.AvailableWorkouts = (await _bll.Workouts.GetAllForUserAsync(userId)).ToList();
            return View("LogWorkout", vm);
        }

        var sets = vm.Sets
            .Where(s => s.ExerciseId != Guid.Empty)
            .Select(s => (s.ExerciseId, s.Sets, s.Reps, s.Weight))
            .ToList();

        var ok = await _bll.WorkoutEntries.UpdateEntryWithSetsAsync(userId, vm.EntryId.Value, vm.WorkoutName, sets, vm.Since.ToUniversalTime(), vm.Notes);
        if (!ok) return NotFound();

        TempData["ToastMessage"] = "Workout updated successfully";
        return RedirectToAction(nameof(Index), new { tab = "history" });
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> DeleteWorkoutEntry([FromQuery] Guid id)
    {
        var userId = GetUserId();
        var ok = await _bll.WorkoutEntries.DeleteAsync(id, userId);
        if (!ok) return NotFound();
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> AddWorkoutToPlan(Guid planId)
    {
        var userId = GetUserId();
        var planName = await _bll.WorkoutPlans.GetPlanNameForUserAsync(userId, planId);
        if (planName == null) return NotFound();

        ViewBag.PlanId = planId;
        ViewBag.PlanName = planName;
        return View(new LogWorkoutViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddWorkoutToPlan(Guid planId, LogWorkoutViewModel vm)
    {
        var userId = GetUserId();
        var planName = await _bll.WorkoutPlans.GetPlanNameForUserAsync(userId, planId);
        if (planName == null) return NotFound();

        if (!vm.Sets.Any(s => s.ExerciseId != Guid.Empty))
            ModelState.AddModelError("", "Add at least one exercise.");

        if (!ModelState.IsValid)
        {
            ViewBag.PlanId = planId;
            ViewBag.PlanName = planName;
            return View(vm);
        }

        var sets = vm.Sets
            .Where(s => s.ExerciseId != Guid.Empty)
            .Select(s => (s.ExerciseId, s.Sets, s.Reps, s.Weight))
            .ToList();

        await _bll.WorkoutPlans.AddWorkoutToPlanAsync(userId, planId, vm.WorkoutName ?? "", sets);

        TempData["ToastMessage"] = "Workout added to plan";
        return RedirectToAction(nameof(Index), new { tab = "plan" });
    }

    [HttpGet]
    public async Task<JsonResult> GetWorkoutExercises(Guid workoutId)
    {
        var userId = GetUserId();
        var exercises = await _bll.Workouts.GetWorkoutExercisesAsync(workoutId, userId);
        return Json(exercises.Select(e => new
        {
            exerciseId = e.ExerciseId,
            exerciseName = e.ExerciseName,
            sets = e.Sets,
            reps = e.Reps,
            weight = e.Weight
        }));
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

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
