using App.Domain;
using App.DTO.v1;

namespace App.BLL.Mappers;

public static class MealEntryMapper
{
    public static MealEntryDto ToDto(MealEntry entity)
    {
        return new MealEntryDto
        {
            Id = entity.Id,
            MealId = entity.MealId,
            MealName = entity.Meal?.MealName?.ToString(),
            MealPlanId = entity.MealPlanId,
            UserId = entity.UserId,
            CoachId = entity.CoachId,
            MealEntryDate = entity.MealEntryDate
        };
    }

    public static MealEntry ToEntity(MealEntryDto dto, Guid userId)
    {
        return new MealEntry
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            MealId = dto.MealId,
            MealPlanId = dto.MealPlanId,
            UserId = userId,
            CoachId = dto.CoachId,
            MealEntryDate = dto.MealEntryDate
        };
    }

    public static void UpdateEntity(MealEntry entity, MealEntryDto dto)
    {
        entity.MealId = dto.MealId;
        entity.MealPlanId = dto.MealPlanId;
        entity.CoachId = dto.CoachId;
        entity.MealEntryDate = dto.MealEntryDate;
    }
}
