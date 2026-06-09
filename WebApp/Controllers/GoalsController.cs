using System.Security.Claims;
using App.Contracts.BLL;
using App.DTO.v1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[Authorize]
public class GoalsController : Controller
{
    private readonly IAppBLL _bll;

    public GoalsController(IAppBLL bll)
    {
        _bll = bll;
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        var summary = await _bll.Goals.GetSummaryForUserAsync(userId);

        return View(new GoalsIndexViewModel
        {
            ActiveCount = summary.ActiveCount,
            CompletedCount = summary.CompletedCount,
            AverageProgress = summary.AverageProgress,
            ActiveGoals = summary.ActiveGoals,
            CompletedGoals = summary.CompletedGoals
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateGoalViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateGoalViewModel vm)
    {
        if (vm.GoalTargetAmount < vm.GoalCurrentAmount)
            ModelState.AddModelError(nameof(vm.GoalTargetAmount),
                "Target value cannot be smaller than current value.");

        if (!ModelState.IsValid) return View(vm);

        var userId = GetUserId();
        await _bll.Goals.CreateAsync(new GoalDto
        {
            GoalName = vm.GoalName,
            GoalDesc = vm.GoalDesc,
            GoalType = vm.GoalType,
            StartLine = vm.StartLine.ToUniversalTime(),
            Deadline = vm.Deadline.ToUniversalTime(),
            GoalCurrentAmount = vm.GoalCurrentAmount,
            GoalTargetAmount = vm.GoalTargetAmount,
            IsCompleted = false
        }, userId);

        TempData["ToastMessage"] = "Goal created successfully";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProgress(Guid id, string currentAmount)
    {
        var normalized = currentAmount?.Replace(',', '.');
        if (!decimal.TryParse(normalized,
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out var amount))
            return RedirectToAction(nameof(Index));

        if (amount < 0 || amount > 99999)
            return RedirectToAction(nameof(Index));

        var userId = GetUserId();
        var updated = await _bll.Goals.UpdateProgressAsync(id, amount, userId);
        if (updated == null) return NotFound();

        TempData["ToastMessage"] = updated.IsCompleted
            ? "Goal completed! Congratulations!"
            : "Progress updated";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var userId = GetUserId();
        var goal = await _bll.Goals.GetByIdAsync(id, userId);
        if (goal == null) return NotFound();
        return View(goal);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserId();
        var deleted = await _bll.Goals.DeleteAsync(id, userId);
        if (!deleted) return NotFound();

        TempData["ToastMessage"] = "Goal deleted";
        return RedirectToAction(nameof(Index));
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
