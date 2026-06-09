using System.Security.Claims;
using App.Contracts.BLL;
using App.Domain.Identity;
using App.DTO.v1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[Authorize]
public class CoachesController : Controller
{
    private readonly IAppBLL _bll;
    private readonly UserManager<AppUser> _userManager;

    public CoachesController(IAppBLL bll, UserManager<AppUser> userManager)
    {
        _bll = bll;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();

        var myRelations = (await _bll.CoachTraineeRelations.GetActiveRelationsForTraineeAsync(userId)).ToList();
        var coachUsers = await _userManager.GetUsersInRoleAsync("coach");
        var coachInfos = coachUsers.Select(c => new CoachUserInfo
        {
            Id = c.Id,
            FirstName = c.FirstName,
            LastName = c.LastName,
            Email = c.Email ?? ""
        });

        var availableCoaches = (await _bll.CoachTraineeRelations.BuildAvailableCoachesAsync(userId, coachInfos))
            .Where(c => !c.IsConnected && !c.IsPending)
            .ToList();

        return View(new CoachesIndexViewModel
        {
            MyRelations = myRelations,
            AvailableCoaches = availableCoaches
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Connect(Guid coachId)
    {
        var userId = GetUserId();

        var coach = await _userManager.FindByIdAsync(coachId.ToString());
        if (coach == null) return NotFound();

        await _bll.CoachTraineeRelations.RequestCoachAsync(userId, coachId);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Disconnect(Guid relationId)
    {
        var userId = GetUserId();
        var ok = await _bll.CoachTraineeRelations.DisconnectAsync(relationId, userId);
        if (!ok) return NotFound();
        return RedirectToAction(nameof(Index));
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
