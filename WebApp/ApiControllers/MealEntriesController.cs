using System.Security.Claims;
using App.Contracts.BLL;
using App.Contracts.DAL;
using App.Domain;
using App.DTO.v1;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[ApiController]
[Route("/api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class MealEntriesController : ControllerBase
{
    private readonly IAppBLL _bll;
    private readonly IAppUOW _uow;

    public MealEntriesController(IAppBLL bll, IAppUOW uow)
    {
        _bll = bll;
        _uow = uow;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MealEntryDto>>> GetMealEntries(
        [FromQuery] string? search, [FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo)
    {
        var userId = GetUserId();
        var entries = await _uow.MealEntries.AllAsync(userId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            entries = entries.Where(me => me.Meal?.MealName.ToString().ToLower().Contains(s) == true);
        }
        if (dateFrom.HasValue)
            entries = entries.Where(me => me.MealEntryDate >= dateFrom.Value.ToUniversalTime());
        if (dateTo.HasValue)
            entries = entries.Where(me => me.MealEntryDate <= dateTo.Value.ToUniversalTime().AddDays(1));

        var list = entries.OrderByDescending(me => me.MealEntryDate).ToList();

        return Ok(list.Select(me => new MealEntryDto
        {
            Id = me.Id,
            MealId = me.MealId,
            MealName = me.Meal?.MealName.ToString(),
            MealEntryDate = me.MealEntryDate,
            Ingredients = me.Meal?.IngredientsInMeal?.Where(i => i.DeleteTime == null).Select(iim => new IngredientInMealDto
            {
                Id = iim.Id,
                IngredientId = iim.IngredientId,
                IngredientName = iim.Ingredient?.IngredientName.ToString(),
                Amount = iim.Amount,
                Kcal_100g = iim.Ingredient?.Kcal_100g ?? 0,
                Protein_100g = iim.Ingredient?.Protein_100g ?? 0,
                Fat_100g = iim.Ingredient?.Fat_100g ?? 0,
                Carbs_100g = iim.Ingredient?.Carbs_100g ?? 0
            }).ToList() ?? new()
        }));
    }

    [HttpPost]
    public async Task<ActionResult<MealEntryDto>> PostMealEntry([FromBody] MealEntryDto dto)
    {
        var userId = GetUserId();

        var meal = await _bll.Meals.GetByIdAsync(dto.MealId, userId);
        if (meal == null) return Forbid();

        dto.UserId = userId;
        dto.MealEntryDate = dto.MealEntryDate.ToUniversalTime();
        var created = await _bll.MealEntries.CreateAsync(dto, userId);
        return CreatedAtAction(nameof(GetMealEntries), created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutMealEntry(Guid id, [FromBody] MealEntryDto dto)
    {
        var userId = GetUserId();
        var entry = await _uow.MealEntries.FindAsync(id, noTracking: false);
        if (entry == null || entry.UserId != userId || entry.DeleteTime != null) return NotFound();

        if (dto.MealId != entry.MealId)
        {
            var newMeal = await _bll.Meals.GetByIdAsync(dto.MealId, userId);
            if (newMeal == null) return Forbid();
            entry.MealId = dto.MealId;
        }
        entry.MealEntryDate = dto.MealEntryDate.ToUniversalTime();
        _uow.MealEntries.Update(entry);
        await _uow.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMealEntry(Guid id)
    {
        var userId = GetUserId();
        var deleted = await _bll.MealEntries.DeleteAsync(id, userId);
        if (!deleted) return NotFound();
        return NoContent();
    }

    private Guid GetUserId() =>
        Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
}
