using System.Security.Claims;
using App.Contracts.BLL;
using App.Contracts.DAL;
using App.Domain;
using App.DTO.v1;
using Asp.Versioning;
using Base.Domain;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[ApiController]
[Route("/api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class MealPlansController : ControllerBase
{
    private readonly IAppBLL _bll;
    private readonly IAppUOW _uow;

    public MealPlansController(IAppBLL bll, IAppUOW uow)
    {
        _bll = bll;
        _uow = uow;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MealPlanWithMealsDto>>> GetMyPlans()
    {
        var userId = GetUserId();
        var plans = (await _uow.MealPlans.AllAsync(userId))
            .OrderByDescending(p => p.Since)
            .ToList();

        var result = new List<MealPlanWithMealsDto>();
        foreach (var plan in plans) result.Add(await BuildDto(plan));
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MealPlanWithMealsDto>> GetPlan(Guid id)
    {
        var userId = GetUserId();
        var plan = await _uow.MealPlans.FindAsync(id);
        if (plan == null || plan.DeleteTime != null) return NotFound();
        if (plan.UserId != userId && plan.CoachId != userId) return NotFound();
        return Ok(await BuildDto(plan));
    }

    [HttpGet("trainee/{traineeId}")]
    [Authorize(Roles = "coach,admin")]
    public async Task<ActionResult<IEnumerable<MealPlanWithMealsDto>>> GetPlansForTrainee(Guid traineeId)
    {
        var coachId = GetUserId();
        if (!await HasRelation(coachId, traineeId)) return Forbid();

        var allPlans = await _uow.MealPlans.AllAsync(traineeId);
        var plans = allPlans
            .Where(p => p.CoachId == coachId && p.DeleteTime == null)
            .OrderByDescending(p => p.Since)
            .ToList();

        var result = new List<MealPlanWithMealsDto>();
        foreach (var plan in plans) result.Add(await BuildDto(plan));
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "coach,admin")]
    public async Task<ActionResult<MealPlanWithMealsDto>> PostPlan([FromBody] CreateMealPlanRequestDto dto)
    {
        var coachId = GetUserId();
        if (!await HasRelation(coachId, dto.TraineeId)) return Forbid();

        var plan = new MealPlan
        {
            MealPlanName = new LangStr(dto.PlanName, "en"),
            MealPlanDesc = dto.PlanDescription != null ? new LangStr(dto.PlanDescription, "en") : null,
            MealNutritionDesc = dto.NutritionNotes,
            Since = dto.Since.ToUniversalTime(),
            Until = dto.Until?.ToUniversalTime(),
            DailyKcalTarget = dto.DailyKcalTarget,
            DailyProteinTarget = dto.DailyProteinTarget,
            CoachId = coachId,
            UserId = dto.TraineeId
        };
        _uow.MealPlans.Add(plan);
        await _uow.SaveChangesAsync();

        foreach (var mealVm in dto.Meals.Where(m => !string.IsNullOrWhiteSpace(m.MealName)))
        {
            var meal = new Meal
            {
                MealName = new LangStr(mealVm.MealName, "en"),
                MealDesc = mealVm.MealDesc != null ? new LangStr(mealVm.MealDesc, "en") : null,
                CoachId = coachId,
                UserId = dto.TraineeId
            };
            _uow.Meals.Add(meal);
            await _uow.SaveChangesAsync();

            foreach (var ing in mealVm.Ingredients.Where(i => i.IngredientId != Guid.Empty))
            {
                _uow.IngredientsInMeals.Add(new IngredientInMeal
                {
                    MealId = meal.Id,
                    IngredientId = ing.IngredientId,
                    Amount = ing.Amount
                });
            }
            await _uow.SaveChangesAsync();
        }

        return CreatedAtAction(nameof(GetPlan), new { id = plan.Id }, await BuildDto(plan));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "coach,admin")]
    public async Task<IActionResult> PutPlan(Guid id, [FromBody] CreateMealPlanRequestDto dto)
    {
        var coachId = GetUserId();
        var plan = await _uow.MealPlans.FindAsync(id, noTracking: false);
        if (plan == null || plan.CoachId != coachId || plan.DeleteTime != null) return NotFound();
        if (!await HasRelation(coachId, plan.UserId)) return Forbid();

        plan.MealPlanName = new LangStr(dto.PlanName, "en");
        plan.MealPlanDesc = dto.PlanDescription != null ? new LangStr(dto.PlanDescription, "en") : null;
        plan.MealNutritionDesc = dto.NutritionNotes;
        plan.Since = dto.Since.ToUniversalTime();
        plan.Until = dto.Until?.ToUniversalTime();
        plan.DailyKcalTarget = dto.DailyKcalTarget;
        plan.DailyProteinTarget = dto.DailyProteinTarget;
        _uow.MealPlans.Update(plan);
        await _uow.SaveChangesAsync();

        var allMeals = await _uow.Meals.AllAsync(plan.UserId);
        var oldMeals = allMeals
            .Where(m => m.CoachId == coachId && m.DeleteTime == null)
            .ToList();
        foreach (var m in oldMeals)
        {
            m.DeleteTime = DateTime.UtcNow;
            _uow.Meals.Update(m);
        }
        await _uow.SaveChangesAsync();

        foreach (var mealVm in dto.Meals.Where(m => !string.IsNullOrWhiteSpace(m.MealName)))
        {
            var meal = new Meal
            {
                MealName = new LangStr(mealVm.MealName, "en"),
                MealDesc = mealVm.MealDesc != null ? new LangStr(mealVm.MealDesc, "en") : null,
                CoachId = coachId,
                UserId = plan.UserId
            };
            _uow.Meals.Add(meal);
            await _uow.SaveChangesAsync();

            foreach (var ing in mealVm.Ingredients.Where(i => i.IngredientId != Guid.Empty))
            {
                _uow.IngredientsInMeals.Add(new IngredientInMeal
                {
                    MealId = meal.Id,
                    IngredientId = ing.IngredientId,
                    Amount = ing.Amount
                });
            }
            await _uow.SaveChangesAsync();
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "coach,admin")]
    public async Task<IActionResult> DeletePlan(Guid id)
    {
        var coachId = GetUserId();
        var plan = await _uow.MealPlans.FindAsync(id, noTracking: false);
        if (plan == null || plan.CoachId != coachId || plan.DeleteTime != null) return NotFound();
        plan.DeleteTime = DateTime.UtcNow;
        _uow.MealPlans.Update(plan);
        await _uow.SaveChangesAsync();
        return NoContent();
    }

    private async Task<MealPlanWithMealsDto> BuildDto(MealPlan plan)
    {
        List<Meal> meals;
        if (plan.CoachId.HasValue)
        {
            var allMeals = await _uow.Meals.AllAsync(plan.UserId);
            meals = allMeals
                .Where(m => m.CoachId == plan.CoachId && m.DeleteTime == null)
                .ToList();
        }
        else
        {
            meals = new List<Meal>();
        }

        return new MealPlanWithMealsDto
        {
            Id = plan.Id,
            MealPlanName = plan.MealPlanName.ToString(),
            MealPlanDesc = plan.MealPlanDesc?.ToString(),
            MealNutritionDesc = plan.MealNutritionDesc,
            Since = plan.Since,
            Until = plan.Until,
            DailyKcalTarget = plan.DailyKcalTarget,
            DailyProteinTarget = plan.DailyProteinTarget,
            UserId = plan.UserId,
            CoachId = plan.CoachId,
            Meals = meals.Select(m => new MealWithIngredientsDto
            {
                Id = m.Id,
                MealName = m.MealName.ToString(),
                MealDesc = m.MealDesc?.ToString(),
                MealNutritionDesc = m.MealNutritionDesc,
                UserId = m.UserId,
                CoachId = m.CoachId,
                Ingredients = m.IngredientsInMeal?.Where(i => i.DeleteTime == null).Select(i => new IngredientInMealDto
                {
                    Id = i.Id,
                    IngredientId = i.IngredientId,
                    IngredientName = i.Ingredient?.IngredientName.ToString(),
                    Amount = i.Amount,
                    Kcal_100g = i.Ingredient?.Kcal_100g ?? 0,
                    Protein_100g = i.Ingredient?.Protein_100g ?? 0,
                    Fat_100g = i.Ingredient?.Fat_100g ?? 0,
                    Carbs_100g = i.Ingredient?.Carbs_100g ?? 0
                }).ToList() ?? new()
            }).ToList()
        };
    }

    private async Task<bool> HasRelation(Guid coachId, Guid traineeId)
    {
        var relation = await _uow.CoachTraineeRelations.GetRelationAsync(coachId, traineeId);
        return relation != null && relation.EndTime == null && relation.DeleteTime == null;
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
