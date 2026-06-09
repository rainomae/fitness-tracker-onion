using App.Contracts.BLL;
using App.Domain.Identity;
using App.DTO.v1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.Areas.Admin.ViewModels;

namespace WebApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "admin")]
public class AdminController : Controller
{
    private readonly IAppBLL _bll;
    private readonly UserManager<AppUser> _userManager;

    public AdminController(IAppBLL bll, UserManager<AppUser> userManager)
    {
        _bll = bll;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new AdminIndexViewModel
        {
            ExerciseCount = await _bll.Exercises.GetActiveCountAsync(),
            IngredientCount = await _bll.Ingredients.GetActiveCountAsync(),
            UserCount = _userManager.Users.Count(),
            RelationCount = await _bll.CoachTraineeRelations.GetActiveCountAsync()
        };
        return View(vm);
    }

    // ----- Coach-Trainee Relations -----

    public async Task<IActionResult> Relations()
    {
        var relations = (await _bll.CoachTraineeRelations.GetAllForAdminAsync()).ToList();
        var coaches = await _userManager.GetUsersInRoleAsync("coach");
        var trainees = await _userManager.GetUsersInRoleAsync("trainee");

        return View(new RelationsViewModel
        {
            Relations = relations,
            Coaches = coaches.OrderBy(c => c.LastName).ToList(),
            Trainees = trainees.OrderBy(t => t.LastName).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignRelation(Guid coachId, Guid traineeId)
    {
        await _bll.CoachTraineeRelations.AdminAssignAsync(coachId, traineeId);
        return RedirectToAction(nameof(Relations));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EndRelation(Guid id)
    {
        await _bll.CoachTraineeRelations.EndRelationAdminAsync(id);
        return RedirectToAction(nameof(Relations));
    }

    // ----- Exercises -----

    public async Task<IActionResult> Exercises()
    {
        var exercises = (await _bll.Exercises.GetAllAsync())
            .OrderBy(e => e.ExerciseType)
            .ToList();
        return View(exercises);
    }

    [HttpGet]
    public IActionResult CreateExercise() => View(new ExerciseFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateExercise(ExerciseFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        await _bll.Exercises.CreateAsync(new ExerciseDto
        {
            ExerciseName = vm.NameEn,
            ExerciseType = vm.ExerciseType,
            ExerciseDesc = vm.DescEn
        });
        return RedirectToAction(nameof(Exercises));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteExercise(Guid id)
    {
        await _bll.Exercises.DeleteAsync(id);
        return RedirectToAction(nameof(Exercises));
    }

    // ----- Ingredients -----

    public async Task<IActionResult> Ingredients()
    {
        var ingredients = (await _bll.Ingredients.GetAllAsync())
            .OrderBy(i => i.IngredientName)
            .ToList();
        return View(ingredients);
    }

    [HttpGet]
    public IActionResult CreateIngredient() => View(new IngredientFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateIngredient(IngredientFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        await _bll.Ingredients.CreateAsync(new IngredientDto
        {
            IngredientName = vm.NameEn,
            Kcal_100g = vm.Kcal,
            Protein_100g = vm.Protein,
            Fat_100g = vm.Fat,
            Carbs_100g = vm.Carbs
        });
        return RedirectToAction(nameof(Ingredients));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteIngredient(Guid id)
    {
        await _bll.Ingredients.DeleteAsync(id);
        return RedirectToAction(nameof(Ingredients));
    }

    // ----- Users -----

    public async Task<IActionResult> Users()
    {
        var users = _userManager.Users.OrderBy(u => u.LastName).ThenBy(u => u.FirstName).ToList();
        var vm = new List<UserWithRoleViewModel>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            vm.Add(new UserWithRoleViewModel { User = user, Role = roles.FirstOrDefault() ?? "" });
        }
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> EditUser(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null) return NotFound();

        var roles = await _userManager.GetRolesAsync(user);
        var vm = new EditUserViewModel
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email!,
            Role = roles.FirstOrDefault() ?? ""
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditUser(EditUserViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await _userManager.FindByIdAsync(vm.Id.ToString());
        if (user == null) return NotFound();

        user.FirstName = vm.FirstName;
        user.LastName = vm.LastName;
        user.Email = vm.Email;
        user.UserName = vm.Email;
        user.NormalizedEmail = vm.Email.ToUpperInvariant();
        user.NormalizedUserName = vm.Email.ToUpperInvariant();
        await _userManager.UpdateAsync(user);

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (!currentRoles.Contains(vm.Role))
        {
            if (currentRoles.Contains("coach") && vm.Role != "coach")
            {
                if (await _bll.CoachTraineeRelations.HasActiveTraineesAsync(user.Id))
                {
                    ModelState.AddModelError("Role", "Cannot change role: this coach has active trainees. End all relations first.");
                    return View(vm);
                }
            }
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, vm.Role);
        }

        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var currentUserId = _userManager.GetUserId(User);
        if (id.ToString() == currentUserId) return RedirectToAction(nameof(Users));

        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user != null) await _userManager.DeleteAsync(user);

        return RedirectToAction(nameof(Users));
    }
}
