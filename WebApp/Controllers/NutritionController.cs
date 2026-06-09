using System.Security.Claims;
using App.Contracts.BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[Authorize]
public class NutritionController : Controller
{
    private readonly IAppBLL _bll;

    public NutritionController(IAppBLL bll)
    {
        _bll = bll;
    }

    public async Task<IActionResult> Index(string? tab, string? search, string? dateFrom, string? dateTo)
    {
        var userId = GetUserId();
        var vm = new NutritionIndexViewModel
        {
            ActiveTab = tab ?? "plan",
            Search = search,
            DateFrom = dateFrom,
            DateTo = dateTo
        };

        var todayMeals = (await _bll.MealEntries.GetEntriesWithMacrosForUserAsync(userId, todayOnly: true, null, null, null)).ToList();
        vm.TodayMeals = todayMeals;
        foreach (var m in todayMeals)
        {
            vm.TodayCalories += m.Calories;
            vm.TodayProtein += m.Protein;
            vm.TodayFat += m.Fat;
            vm.TodayCarbs += m.Carbs;
        }

        vm.ActiveMealPlan = await _bll.MealPlans.GetActiveForUserAsync(userId);
        if (vm.ActiveMealPlan != null)
        {
            vm.DailyCalorieTarget = vm.ActiveMealPlan.DailyKcalTarget;
            vm.DailyProteinTarget = vm.ActiveMealPlan.DailyProteinTarget;
        }

        vm.MealPlansWithMeals = (await _bll.MealPlans.GetPlansWithCoachMealsForUserAsync(userId)).ToList();

        DateTime? from = (tab == "history" && DateTime.TryParse(dateFrom, out var f)) ? f.ToUniversalTime() : null;
        DateTime? to = (tab == "history" && DateTime.TryParse(dateTo, out var t)) ? t.ToUniversalTime().AddDays(1) : null;
        var historySearch = tab == "history" ? search : null;
        vm.RecentMealEntries = (await _bll.MealEntries.GetEntriesWithMacrosForUserAsync(userId, todayOnly: false, historySearch, from, to)).ToList();

        vm.Ingredients = (await _bll.Ingredients.GetLibraryAsync())
            .OrderBy(i => i.Name)
            .ToList();

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> LogMeal()
    {
        var userId = GetUserId();
        var vm = new LogMealViewModel
        {
            AvailableMeals = (await _bll.Meals.GetAllForUserAsync(userId))
                .OrderBy(m => m.MealName)
                .ToList(),
            RecentMeals = (await _bll.MealEntries.GetRecentMealItemsForUserAsync(userId, 5)).ToList()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LogMeal(LogMealViewModel vm)
    {
        var userId = GetUserId();
        var hasExistingMeal = vm.MealId.HasValue && vm.MealId.Value != Guid.Empty;
        var hasCustomIngredients = vm.Ingredients.Any(i => i.IngredientId != Guid.Empty);

        if (!hasExistingMeal && !hasCustomIngredients)
            ModelState.AddModelError("", "Select an existing meal or add ingredients for a custom meal.");

        if (!ModelState.IsValid)
        {
            vm.AvailableMeals = (await _bll.Meals.GetAllForUserAsync(userId))
                .OrderBy(m => m.MealName)
                .ToList();
            return View(vm);
        }

        if (hasExistingMeal)
        {
            var result = await _bll.MealEntries.LogExistingMealAsync(userId, vm.MealId!.Value, vm.MealEntryDate.ToUniversalTime());
            if (result == null) return Forbid();
        }
        else
        {
            var ingredients = vm.Ingredients
                .Where(i => i.IngredientId != Guid.Empty)
                .Select(i => (i.IngredientId, i.Amount))
                .ToList();
            await _bll.MealEntries.LogCustomMealAsync(userId, vm.CustomMealName ?? "", ingredients, vm.MealEntryDate.ToUniversalTime());
        }

        TempData["ToastMessage"] = "Meal logged successfully";
        return RedirectToAction(nameof(Index), new { tab = "history" });
    }

    [HttpGet]
    public async Task<IActionResult> EditMealEntry(Guid id)
    {
        var userId = GetUserId();
        var data = await _bll.MealEntries.GetEntryEditDataAsync(id, userId);
        if (data == null) return NotFound();

        var vm = new LogMealViewModel
        {
            EntryId = id,
            MealId = data.MealId,
            CustomMealName = data.MealName,
            MealEntryDate = data.MealEntryDate.ToLocalTime(),
            Ingredients = data.Ingredients.Select(i => new LogMealIngredientViewModel
            {
                IngredientId = i.IngredientId,
                Amount = i.Amount
            }).ToList(),
            AvailableMeals = (await _bll.Meals.GetAllForUserAsync(userId))
                .OrderBy(m => m.MealName)
                .ToList()
        };
        return View("LogMeal", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditMealEntry(LogMealViewModel vm)
    {
        if (!vm.EntryId.HasValue) return BadRequest();
        var userId = GetUserId();

        var hasExistingMeal = vm.MealId.HasValue && vm.MealId.Value != Guid.Empty;
        var hasCustomIngredients = vm.Ingredients.Any(i => i.IngredientId != Guid.Empty);

        if (!hasExistingMeal && !hasCustomIngredients)
            ModelState.AddModelError("", "Select an existing meal or add ingredients for a custom meal.");

        if (!ModelState.IsValid)
        {
            vm.AvailableMeals = (await _bll.Meals.GetAllForUserAsync(userId))
                .OrderBy(m => m.MealName)
                .ToList();
            return View("LogMeal", vm);
        }

        if (hasCustomIngredients)
        {
            var ingredients = vm.Ingredients
                .Where(i => i.IngredientId != Guid.Empty)
                .Select(i => (i.IngredientId, i.Amount))
                .ToList();
            var ok = await _bll.MealEntries.UpdateEntryWithCustomMealAsync(userId, vm.EntryId.Value, vm.CustomMealName, ingredients, vm.MealEntryDate.ToUniversalTime());
            if (!ok) return NotFound();
        }
        else if (hasExistingMeal)
        {
            var ok = await _bll.MealEntries.UpdateEntryWithExistingMealAsync(userId, vm.EntryId.Value, vm.MealId!.Value, vm.MealEntryDate.ToUniversalTime());
            if (!ok) return NotFound();
        }

        TempData["ToastMessage"] = "Meal updated successfully";
        return RedirectToAction(nameof(Index), new { tab = "history" });
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> DeleteMealEntry([FromQuery] Guid id)
    {
        var userId = GetUserId();
        var ok = await _bll.MealEntries.DeleteAsync(id, userId);
        if (!ok) return NotFound();
        return Ok();
    }

    [HttpGet]
    public async Task<JsonResult> GetAllIngredients()
    {
        var ingredients = await _bll.Ingredients.GetLibraryAsync();
        return Json(ingredients.Select(i => new
        {
            id = i.Id,
            name = i.Name,
            kcal = i.Kcal_100g,
            protein = i.Protein_100g,
            fat = i.Fat_100g,
            carbs = i.Carbs_100g
        }));
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
