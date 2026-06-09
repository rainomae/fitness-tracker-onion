using App.BLL.Mappers;
using App.Contracts.BLL.Services;
using App.Contracts.DAL;
using App.DTO.v1;

namespace App.BLL.Services;

public class MealEntryService : IMealEntryService
{
    private readonly IAppUOW _uow;

    public MealEntryService(IAppUOW uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<MealEntryDto>> GetAllForUserAsync(Guid userId)
    {
        var entities = await _uow.MealEntries.AllAsync(userId);
        return entities.Select(MealEntryMapper.ToDto);
    }

    public async Task<MealEntryDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var entity = await _uow.MealEntries.FindAsync(id);
        if (entity == null || entity.UserId != userId) return null;
        return MealEntryMapper.ToDto(entity);
    }

    public async Task<MealEntryDto> CreateAsync(MealEntryDto dto, Guid userId)
    {
        var entity = MealEntryMapper.ToEntity(dto, userId);
        _uow.MealEntries.Add(entity);
        await _uow.SaveChangesAsync();
        return MealEntryMapper.ToDto(entity);
    }

    public async Task<MealEntryDto> UpdateAsync(MealEntryDto dto, Guid userId)
    {
        var entity = await _uow.MealEntries.FindAsync(dto.Id, noTracking: false);
        if (entity == null || entity.UserId != userId)
            throw new KeyNotFoundException($"MealEntry {dto.Id} not found for user {userId}.");
        MealEntryMapper.UpdateEntity(entity, dto);
        _uow.MealEntries.Update(entity);
        await _uow.SaveChangesAsync();
        return MealEntryMapper.ToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var entity = await _uow.MealEntries.FindAsync(id);
        if (entity == null || entity.UserId != userId) return false;
        await _uow.MealEntries.RemoveAsync(id);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<NutritionTotalsDto> GetNutritionForDateAsync(Guid userId, DateTime date)
    {
        var totals = new NutritionTotalsDto();
        var day = date.Date;
        var entries = (await _uow.MealEntries.AllAsync(userId))
            .Where(me => me.DeleteTime == null && me.MealEntryDate.Date == day);

        foreach (var entry in entries)
        {
            if (entry.Meal?.IngredientsInMeal == null) continue;
            foreach (var iim in entry.Meal.IngredientsInMeal)
            {
                if (iim.Ingredient == null || iim.DeleteTime != null) continue;
                var factor = iim.Amount / 100m;
                totals.Calories += iim.Ingredient.Kcal_100g * factor;
                totals.Protein += iim.Ingredient.Protein_100g * factor;
                totals.Fat += iim.Ingredient.Fat_100g * factor;
                totals.Carbs += iim.Ingredient.Carbs_100g * factor;
            }
        }

        return totals;
    }

    public async Task<IEnumerable<MealEntryWithMacrosDto>> GetEntriesWithMacrosForUserAsync(Guid userId, bool todayOnly, string? search, DateTime? dateFrom, DateTime? dateTo)
    {
        var today = DateTime.UtcNow.Date;
        var entries = (await _uow.MealEntries.AllAsync(userId))
            .Where(me => me.DeleteTime == null)
            .AsEnumerable();

        if (todayOnly)
            entries = entries.Where(me => me.MealEntryDate.Date == today);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            entries = entries.Where(me => me.Meal != null && me.Meal.MealName.ToString().ToLower().Contains(s));
        }

        if (dateFrom.HasValue) entries = entries.Where(me => me.MealEntryDate >= dateFrom.Value);
        if (dateTo.HasValue) entries = entries.Where(me => me.MealEntryDate <= dateTo.Value);

        return entries
            .OrderByDescending(me => me.MealEntryDate)
            .Select(BuildEntryWithMacros)
            .ToList();
    }

    private static MealEntryWithMacrosDto BuildEntryWithMacros(App.Domain.MealEntry entry)
    {
        var dto = new MealEntryWithMacrosDto
        {
            Id = entry.Id,
            MealId = entry.MealId,
            MealName = entry.Meal?.MealName.ToString() ?? "",
            MealEntryDate = entry.MealEntryDate
        };
        if (entry.Meal?.IngredientsInMeal == null) return dto;

        foreach (var iim in entry.Meal.IngredientsInMeal)
        {
            if (iim.Ingredient == null || iim.DeleteTime != null) continue;
            var factor = iim.Amount / 100m;
            var detail = new IngredientDetailDto
            {
                IngredientId = iim.IngredientId,
                Name = iim.Ingredient.IngredientName.ToString(),
                AmountG = iim.Amount,
                Calories = iim.Ingredient.Kcal_100g * factor,
                Protein = iim.Ingredient.Protein_100g * factor,
                Fat = iim.Ingredient.Fat_100g * factor,
                Carbs = iim.Ingredient.Carbs_100g * factor
            };
            dto.Calories += detail.Calories;
            dto.Protein += detail.Protein;
            dto.Fat += detail.Fat;
            dto.Carbs += detail.Carbs;
            dto.IngredientDetails.Add(detail);
        }

        return dto;
    }

    public async Task<IEnumerable<RecentMealItemDto>> GetRecentMealItemsForUserAsync(Guid userId, int count)
    {
        var entries = (await _uow.MealEntries.AllAsync(userId))
            .Where(me => me.DeleteTime == null)
            .OrderByDescending(me => me.MealEntryDate)
            .Take(count);

        return entries.Select(me => new RecentMealItemDto
        {
            MealId = me.MealId,
            Name = me.Meal?.MealName.ToString() ?? "",
            Date = me.MealEntryDate.ToString("dd.MM")
        }).ToList();
    }

    public async Task<MealEntryDto?> LogExistingMealAsync(Guid userId, Guid mealId, DateTime mealEntryDate)
    {
        var meal = await _uow.Meals.FindAsync(mealId);
        if (meal == null || meal.UserId != userId || meal.DeleteTime != null) return null;

        var entry = new App.Domain.MealEntry
        {
            Id = Guid.NewGuid(),
            MealId = mealId,
            UserId = userId,
            MealEntryDate = mealEntryDate
        };
        _uow.MealEntries.Add(entry);
        await _uow.SaveChangesAsync();
        return MealEntryMapper.ToDto(entry);
    }

    public async Task<MealEntryDto> LogCustomMealAsync(Guid userId, string mealName, List<(Guid IngredientId, decimal Amount)> ingredients, DateTime mealEntryDate)
    {
        var name = string.IsNullOrWhiteSpace(mealName) ? $"Meal {mealEntryDate:dd.MM.yyyy}" : mealName;
        var meal = new App.Domain.Meal
        {
            Id = Guid.NewGuid(),
            MealName = new Base.Domain.LangStr(name, "en"),
            UserId = userId
        };
        _uow.Meals.Add(meal);
        await _uow.SaveChangesAsync();

        foreach (var (ingredientId, amount) in ingredients.Where(i => i.IngredientId != Guid.Empty))
        {
            _uow.IngredientsInMeals.Add(new App.Domain.IngredientInMeal
            {
                Id = Guid.NewGuid(),
                MealId = meal.Id,
                IngredientId = ingredientId,
                Amount = amount
            });
        }

        var entry = new App.Domain.MealEntry
        {
            Id = Guid.NewGuid(),
            MealId = meal.Id,
            UserId = userId,
            MealEntryDate = mealEntryDate
        };
        _uow.MealEntries.Add(entry);
        await _uow.SaveChangesAsync();
        return MealEntryMapper.ToDto(entry);
    }

    public async Task<bool> UpdateEntryWithExistingMealAsync(Guid userId, Guid entryId, Guid mealId, DateTime mealEntryDate)
    {
        var entry = await _uow.MealEntries.FindAsync(entryId, noTracking: false);
        if (entry == null || entry.UserId != userId || entry.DeleteTime != null) return false;

        entry.MealId = mealId;
        entry.MealEntryDate = mealEntryDate;
        _uow.MealEntries.Update(entry);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<MealEntryEditDataDto?> GetEntryEditDataAsync(Guid entryId, Guid userId)
    {
        var entry = await _uow.MealEntries.FindAsync(entryId);
        if (entry == null || entry.UserId != userId || entry.DeleteTime != null) return null;

        var dto = new MealEntryEditDataDto
        {
            Id = entry.Id,
            MealId = entry.MealId,
            MealName = entry.Meal?.MealName.ToString() ?? "",
            MealEntryDate = entry.MealEntryDate
        };
        if (entry.Meal?.IngredientsInMeal != null)
        {
            dto.Ingredients = entry.Meal.IngredientsInMeal
                .Where(i => i.DeleteTime == null)
                .Select(i => (i.IngredientId, i.Amount))
                .ToList();
        }
        return dto;
    }

    public async Task<bool> UpdateEntryWithCustomMealAsync(Guid userId, Guid entryId, string? customMealName, List<(Guid IngredientId, decimal Amount)> ingredients, DateTime mealEntryDate)
    {
        var entry = await _uow.MealEntries.FindAsync(entryId, noTracking: false);
        if (entry == null || entry.UserId != userId || entry.DeleteTime != null) return false;

        var meal = await _uow.Meals.FindAsync(entry.MealId, noTracking: false);
        if (meal == null || meal.UserId != userId) return false;

        if (!string.IsNullOrWhiteSpace(customMealName))
            meal.MealName = new Base.Domain.LangStr(customMealName, "en");
        _uow.Meals.Update(meal);

        var existingIims = (await _uow.IngredientsInMeals.AllAsync())
            .Where(i => i.MealId == meal.Id && i.DeleteTime == null)
            .ToList();
        foreach (var i in existingIims)
        {
            var tracked = await _uow.IngredientsInMeals.FindAsync(i.Id, noTracking: false);
            if (tracked != null)
            {
                tracked.DeleteTime = DateTime.UtcNow;
                _uow.IngredientsInMeals.Update(tracked);
            }
        }

        foreach (var (ingredientId, amount) in ingredients.Where(i => i.IngredientId != Guid.Empty))
        {
            _uow.IngredientsInMeals.Add(new App.Domain.IngredientInMeal
            {
                Id = Guid.NewGuid(),
                MealId = meal.Id,
                IngredientId = ingredientId,
                Amount = amount
            });
        }

        entry.MealEntryDate = mealEntryDate;
        _uow.MealEntries.Update(entry);
        await _uow.SaveChangesAsync();
        return true;
    }
}
