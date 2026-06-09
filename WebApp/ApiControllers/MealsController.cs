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
using Microsoft.EntityFrameworkCore;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[ApiController]
[Route("/api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class MealsController : ControllerBase
{
    private readonly IAppBLL _bll;
    private readonly IAppUOW _uow;

    public MealsController(IAppBLL bll, IAppUOW uow)
    {
        _bll = bll;
        _uow = uow;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MealWithIngredientsDto>>> GetMeals()
    {
        var userId = GetUserId();
        var meals = await _uow.Meals.AllAsync(userId);
        return Ok(meals.OrderBy(m => m.MealName.ToString()).Select(ToDto).ToList());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MealWithIngredientsDto>> GetMeal(Guid id)
    {
        var userId = GetUserId();
        var m = await _uow.Meals.FindAsync(id);
        if (m == null || m.UserId != userId || m.DeleteTime != null) return NotFound();
        return Ok(ToDto(m));
    }

    [HttpPost]
    public async Task<ActionResult<MealWithIngredientsDto>> PostMeal([FromBody] CreateMealRequestDto dto)
    {
        var userId = GetUserId();
        var meal = new Meal
        {
            MealName = new LangStr(dto.MealName, "en"),
            MealDesc = dto.MealDesc != null ? new LangStr(dto.MealDesc, "en") : null,
            UserId = userId
        };
        _uow.Meals.Add(meal);
        await _uow.SaveChangesAsync();

        foreach (var ing in dto.Ingredients.Where(i => i.IngredientId != Guid.Empty))
        {
            _uow.IngredientsInMeals.Add(new IngredientInMeal
            {
                MealId = meal.Id,
                IngredientId = ing.IngredientId,
                Amount = ing.Amount
            });
        }
        await _uow.SaveChangesAsync();

        var created = await _uow.Meals.FindAsync(meal.Id);
        return CreatedAtAction(nameof(GetMeal), new { id = meal.Id }, ToDto(created!));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutMeal(Guid id, [FromBody] CreateMealRequestDto dto)
    {
        var userId = GetUserId();
        var meal = await _uow.Meals.FindAsync(id, noTracking: false);
        if (meal == null || meal.UserId != userId || meal.DeleteTime != null) return NotFound();

        meal.MealName = new LangStr(dto.MealName, "en");
        meal.MealDesc = dto.MealDesc != null ? new LangStr(dto.MealDesc, "en") : null;
        _uow.Meals.Update(meal);
        await _uow.SaveChangesAsync();

        var old = (await _uow.IngredientsInMeals.AllAsync())
            .Where(i => i.MealId == id && i.DeleteTime == null)
            .ToList();
        foreach (var i in old)
        {
            i.DeleteTime = DateTime.UtcNow;
            _uow.IngredientsInMeals.Update(i);
        }
        await _uow.SaveChangesAsync();

        foreach (var ing in dto.Ingredients.Where(i => i.IngredientId != Guid.Empty))
        {
            _uow.IngredientsInMeals.Add(new IngredientInMeal
            {
                MealId = id,
                IngredientId = ing.IngredientId,
                Amount = ing.Amount
            });
        }
        await _uow.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMeal(Guid id)
    {
        var userId = GetUserId();
        var deleted = await _bll.Meals.DeleteAsync(id, userId);
        if (!deleted) return NotFound();
        return NoContent();
    }

    private static MealWithIngredientsDto ToDto(Meal m) => new()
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
    };

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
