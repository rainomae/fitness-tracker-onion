using System.Security.Claims;
using App.Contracts.BLL;
using App.DTO.v1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[Authorize]
public class HealthController : Controller
{
    private readonly IAppBLL _bll;

    public HealthController(IAppBLL bll)
    {
        _bll = bll;
    }

    public async Task<IActionResult> Index(string? search, string? dateFrom, string? dateTo)
    {
        var userId = GetUserId();

        DateTime? from = DateTime.TryParse(dateFrom, out var f) ? f.ToUniversalTime() : null;
        DateTime? to = DateTime.TryParse(dateTo, out var t) ? t.ToUniversalTime().AddDays(1) : null;

        var entries = (await _bll.HealthEntries.GetFilteredForUserAsync(userId, search, from, to)).ToList();
        var summary = await _bll.HealthEntries.GetSummaryForUserAsync(userId);

        var vm = new HealthIndexViewModel
        {
            RecentEntries = entries,
            Search = search,
            DateFrom = dateFrom,
            DateTo = dateTo,
            CurrentWeightKg = summary.CurrentWeightKg,
            WeightChangeSinceYesterday = summary.WeightChangeSinceYesterday,
            LastSleepHours = summary.LastSleepHours,
            AvgSleepHours = summary.AvgSleepHours,
            LastRestingHeartRate = summary.LastRestingHeartRate,
            LastMood = summary.LastMood
        };

        return View(vm);
    }

    [HttpGet]
    public IActionResult LogHealth()
    {
        return View(new LogHealthViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LogHealth(LogHealthViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var userId = GetUserId();
        await _bll.HealthEntries.CreateAsync(new HealthEntryDto
        {
            Since = vm.Since.ToUniversalTime(),
            BodyWeightKg = vm.BodyWeightKg,
            HoursOfSleep = vm.HoursOfSleep,
            RestingHeartRate = vm.RestingHeartRate,
            FeelingOrGoal = vm.FeelingOrGoal
        }, userId);

        TempData["ToastMessage"] = "Health entry logged successfully";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserId();
        var deleted = await _bll.HealthEntries.DeleteAsync(id, userId);
        if (!deleted) return NotFound();

        TempData["ToastMessage"] = "Health entry deleted";
        return RedirectToAction(nameof(Index));
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
