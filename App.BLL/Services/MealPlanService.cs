using App.BLL.Mappers;
using App.Contracts.BLL.Services;
using App.Contracts.DAL;
using App.DTO.v1;

namespace App.BLL.Services;

public class MealPlanService : IMealPlanService
{
    private readonly IAppUOW _uow;

    public MealPlanService(IAppUOW uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<MealPlanDto>> GetAllForUserAsync(Guid userId)
    {
        var entities = await _uow.MealPlans.AllAsync(userId);
        return entities.Select(MealPlanMapper.ToDto);
    }

    public async Task<MealPlanDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var entity = await _uow.MealPlans.FindAsync(id);
        if (entity == null || entity.UserId != userId) return null;
        return MealPlanMapper.ToDto(entity);
    }

    public async Task<MealPlanDto> CreateAsync(MealPlanDto dto, Guid userId)
    {
        var entity = MealPlanMapper.ToEntity(dto, userId);
        _uow.MealPlans.Add(entity);
        await _uow.SaveChangesAsync();
        return MealPlanMapper.ToDto(entity);
    }

    public async Task<MealPlanDto> UpdateAsync(MealPlanDto dto, Guid userId)
    {
        var entity = await _uow.MealPlans.FindAsync(dto.Id, noTracking: false);
        if (entity == null || entity.UserId != userId)
            throw new KeyNotFoundException($"MealPlan {dto.Id} not found for user {userId}.");
        MealPlanMapper.UpdateEntity(entity, dto);
        _uow.MealPlans.Update(entity);
        await _uow.SaveChangesAsync();
        return MealPlanMapper.ToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var entity = await _uow.MealPlans.FindAsync(id);
        if (entity == null || entity.UserId != userId) return false;
        await _uow.MealPlans.RemoveAsync(id);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<MealPlanDto?> GetActiveForUserAsync(Guid userId)
    {
        var now = DateTime.UtcNow;
        var entity = (await _uow.MealPlans.AllAsync(userId))
            .Where(mp => mp.Since <= now && (mp.Until == null || mp.Until >= now))
            .OrderByDescending(mp => mp.Since)
            .FirstOrDefault();
        return entity == null ? null : MealPlanMapper.ToDto(entity);
    }

    public async Task<IEnumerable<MealPlanWithMacroMealsDto>> GetPlansWithCoachMealsForUserAsync(Guid userId)
    {
        var allPlans = (await _uow.MealPlans.AllAsync(userId))
            .OrderByDescending(mp => mp.Since)
            .ToList();
        var allMeals = (await _uow.Meals.AllAsync(userId)).ToList();

        var result = new List<MealPlanWithMacroMealsDto>();
        foreach (var plan in allPlans)
        {
            var dto = new MealPlanWithMacroMealsDto
            {
                Id = plan.Id,
                MealPlanName = plan.MealPlanName.ToString(),
                MealPlanDesc = plan.MealPlanDesc?.ToString(),
                MealNutritionDesc = plan.MealNutritionDesc,
                Since = plan.Since,
                Until = plan.Until,
                DailyKcalTarget = plan.DailyKcalTarget,
                DailyProteinTarget = plan.DailyProteinTarget,
                CoachId = plan.CoachId
            };

            if (plan.CoachId.HasValue)
            {
                var coachMeals = allMeals.Where(m => m.CoachId == plan.CoachId);
                foreach (var meal in coachMeals)
                {
                    var mwm = new MealWithMacrosDto
                    {
                        Id = meal.Id,
                        MealName = meal.MealName.ToString()
                    };
                    if (meal.IngredientsInMeal != null)
                    {
                        foreach (var iim in meal.IngredientsInMeal.Where(i => i.DeleteTime == null))
                        {
                            if (iim.Ingredient == null) continue;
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
                            mwm.Calories += detail.Calories;
                            mwm.Protein += detail.Protein;
                            mwm.Fat += detail.Fat;
                            mwm.Carbs += detail.Carbs;
                            mwm.IngredientDetails.Add(detail);
                        }
                    }
                    dto.Meals.Add(mwm);
                }
            }

            result.Add(dto);
        }

        return result;
    }

    public async Task<IEnumerable<MealPlanDto>> GetForCoachAndTraineeAsync(Guid coachId, Guid traineeId)
    {
        var plans = (await _uow.MealPlans.AllAsync(traineeId))
            .Where(p => p.CoachId == coachId && p.DeleteTime == null)
            .OrderByDescending(p => p.Since);
        return plans.Select(MealPlanMapper.ToDto);
    }

    public async Task<Guid?> CreateForTraineeAsync(Guid coachId, CreateMealPlanRequestDto request)
    {
        var relation = await _uow.CoachTraineeRelations.GetRelationAsync(coachId, request.TraineeId);
        if (relation == null || relation.EndTime != null || relation.DeleteTime != null) return null;

        var plan = new App.Domain.MealPlan
        {
            Id = Guid.NewGuid(),
            MealPlanName = new Base.Domain.LangStr(request.PlanName, "en"),
            MealPlanDesc = request.PlanDescription != null ? new Base.Domain.LangStr(request.PlanDescription, "en") : null,
            MealNutritionDesc = request.NutritionNotes,
            Since = request.Since,
            Until = request.Until,
            DailyKcalTarget = request.DailyKcalTarget,
            DailyProteinTarget = request.DailyProteinTarget,
            CoachId = coachId,
            UserId = request.TraineeId
        };
        _uow.MealPlans.Add(plan);
        await _uow.SaveChangesAsync();

        foreach (var mealVm in request.Meals.Where(m => !string.IsNullOrWhiteSpace(m.MealName)))
        {
            var meal = new App.Domain.Meal
            {
                Id = Guid.NewGuid(),
                MealName = new Base.Domain.LangStr(mealVm.MealName, "en"),
                MealDesc = mealVm.MealDesc != null ? new Base.Domain.LangStr(mealVm.MealDesc, "en") : null,
                CoachId = coachId,
                UserId = request.TraineeId
            };
            _uow.Meals.Add(meal);
            await _uow.SaveChangesAsync();

            foreach (var ing in mealVm.Ingredients.Where(i => i.IngredientId != Guid.Empty))
            {
                _uow.IngredientsInMeals.Add(new App.Domain.IngredientInMeal
                {
                    Id = Guid.NewGuid(),
                    MealId = meal.Id,
                    IngredientId = ing.IngredientId,
                    Amount = ing.Amount
                });
            }
            await _uow.SaveChangesAsync();
        }

        return plan.Id;
    }

    public async Task<MealPlanWithMealsDto?> GetPlanForCoachAsync(Guid planId, Guid coachId)
    {
        var plan = await _uow.MealPlans.FindAsync(planId);
        if (plan == null || plan.CoachId != coachId || plan.DeleteTime != null) return null;

        var meals = (await _uow.Meals.AllAsync(plan.UserId))
            .Where(m => m.CoachId == coachId)
            .ToList();

        var dto = new MealPlanWithMealsDto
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
            CoachId = plan.CoachId
        };

        foreach (var meal in meals)
        {
            var mwi = new MealWithIngredientsDto
            {
                Id = meal.Id,
                MealName = meal.MealName.ToString(),
                MealDesc = meal.MealDesc?.ToString(),
                MealNutritionDesc = meal.MealNutritionDesc,
                UserId = meal.UserId,
                CoachId = meal.CoachId,
                Ingredients = meal.IngredientsInMeal?
                    .Where(i => i.DeleteTime == null)
                    .Select(i => new IngredientInMealDto
                    {
                        Id = i.Id,
                        IngredientId = i.IngredientId,
                        IngredientName = i.Ingredient?.IngredientName.ToString(),
                        Amount = i.Amount,
                        Kcal_100g = i.Ingredient?.Kcal_100g ?? 0,
                        Protein_100g = i.Ingredient?.Protein_100g ?? 0,
                        Fat_100g = i.Ingredient?.Fat_100g ?? 0,
                        Carbs_100g = i.Ingredient?.Carbs_100g ?? 0
                    }).ToList() ?? new List<IngredientInMealDto>()
            };
            dto.Meals.Add(mwi);
        }

        return dto;
    }

    public async Task<bool> UpdateForCoachAsync(Guid coachId, Guid planId, CreateMealPlanRequestDto request)
    {
        var plan = await _uow.MealPlans.FindAsync(planId, noTracking: false);
        if (plan == null || plan.CoachId != coachId || plan.DeleteTime != null) return false;

        plan.MealPlanName = new Base.Domain.LangStr(request.PlanName, "en");
        plan.MealPlanDesc = request.PlanDescription != null ? new Base.Domain.LangStr(request.PlanDescription, "en") : null;
        plan.MealNutritionDesc = request.NutritionNotes;
        plan.Since = request.Since;
        plan.Until = request.Until;
        plan.DailyKcalTarget = request.DailyKcalTarget;
        plan.DailyProteinTarget = request.DailyProteinTarget;
        _uow.MealPlans.Update(plan);

        var oldMeals = (await _uow.Meals.AllAsync(plan.UserId))
            .Where(m => m.CoachId == coachId && m.DeleteTime == null)
            .ToList();
        foreach (var m in oldMeals)
        {
            var tracked = await _uow.Meals.FindAsync(m.Id, noTracking: false);
            if (tracked != null)
            {
                tracked.DeleteTime = DateTime.UtcNow;
                _uow.Meals.Update(tracked);
            }
        }
        await _uow.SaveChangesAsync();

        foreach (var mealVm in request.Meals.Where(m => !string.IsNullOrWhiteSpace(m.MealName)))
        {
            var meal = new App.Domain.Meal
            {
                Id = Guid.NewGuid(),
                MealName = new Base.Domain.LangStr(mealVm.MealName, "en"),
                MealDesc = mealVm.MealDesc != null ? new Base.Domain.LangStr(mealVm.MealDesc, "en") : null,
                CoachId = coachId,
                UserId = plan.UserId
            };
            _uow.Meals.Add(meal);
            await _uow.SaveChangesAsync();

            foreach (var ing in mealVm.Ingredients.Where(i => i.IngredientId != Guid.Empty))
            {
                _uow.IngredientsInMeals.Add(new App.Domain.IngredientInMeal
                {
                    Id = Guid.NewGuid(),
                    MealId = meal.Id,
                    IngredientId = ing.IngredientId,
                    Amount = ing.Amount
                });
            }
            await _uow.SaveChangesAsync();
        }

        return true;
    }

    public async Task<bool> DeleteForCoachAsync(Guid planId, Guid coachId)
    {
        var plan = await _uow.MealPlans.FindAsync(planId, noTracking: false);
        if (plan == null || plan.CoachId != coachId || plan.DeleteTime != null) return false;

        plan.DeleteTime = DateTime.UtcNow;
        _uow.MealPlans.Update(plan);
        await _uow.SaveChangesAsync();
        return true;
    }
}
