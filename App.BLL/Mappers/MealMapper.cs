using App.Domain;
using App.DTO.v1;
using Base.Domain;

namespace App.BLL.Mappers;

public static class MealMapper
{
    public static MealDto ToDto(Meal entity)
    {
        return new MealDto
        {
            Id = entity.Id,
            MealName = entity.MealName.ToString(),
            MealDesc = entity.MealDesc?.ToString(),
            MealNutritionDesc = entity.MealNutritionDesc,
            UserId = entity.UserId,
            CoachId = entity.CoachId
        };
    }

    public static Meal ToEntity(MealDto dto, Guid userId)
    {
        return new Meal
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            MealName = new LangStr(dto.MealName),
            MealDesc = dto.MealDesc != null ? new LangStr(dto.MealDesc) : null,
            MealNutritionDesc = dto.MealNutritionDesc,
            UserId = userId,
            CoachId = dto.CoachId
        };
    }

    public static void UpdateEntity(Meal entity, MealDto dto)
    {
        entity.MealName = new LangStr(dto.MealName);
        entity.MealDesc = dto.MealDesc != null ? new LangStr(dto.MealDesc) : null;
        entity.MealNutritionDesc = dto.MealNutritionDesc;
        entity.CoachId = dto.CoachId;
    }
}
