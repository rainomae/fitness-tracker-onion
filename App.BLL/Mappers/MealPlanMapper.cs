using App.Domain;
using App.DTO.v1;
using Base.Domain;

namespace App.BLL.Mappers;

public static class MealPlanMapper
{
    public static MealPlanDto ToDto(MealPlan entity)
    {
        return new MealPlanDto
        {
            Id = entity.Id,
            MealPlanName = entity.MealPlanName.ToString(),
            MealPlanDesc = entity.MealPlanDesc?.ToString(),
            Since = entity.Since,
            Until = entity.Until,
            DailyKcalTarget = entity.DailyKcalTarget,
            DailyProteinTarget = entity.DailyProteinTarget,
            UserId = entity.UserId,
            CoachId = entity.CoachId
        };
    }

    public static MealPlan ToEntity(MealPlanDto dto, Guid userId)
    {
        return new MealPlan
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            MealPlanName = new LangStr(dto.MealPlanName),
            MealPlanDesc = dto.MealPlanDesc != null ? new LangStr(dto.MealPlanDesc) : null,
            Since = dto.Since,
            Until = dto.Until,
            DailyKcalTarget = dto.DailyKcalTarget,
            DailyProteinTarget = dto.DailyProteinTarget,
            UserId = userId,
            CoachId = dto.CoachId
        };
    }

    public static void UpdateEntity(MealPlan entity, MealPlanDto dto)
    {
        entity.MealPlanName = new LangStr(dto.MealPlanName);
        entity.MealPlanDesc = dto.MealPlanDesc != null ? new LangStr(dto.MealPlanDesc) : null;
        entity.Since = dto.Since;
        entity.Until = dto.Until;
        entity.DailyKcalTarget = dto.DailyKcalTarget;
        entity.DailyProteinTarget = dto.DailyProteinTarget;
        entity.CoachId = dto.CoachId;
    }
}
