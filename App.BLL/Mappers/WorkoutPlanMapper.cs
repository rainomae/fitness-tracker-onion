using App.Domain;
using App.DTO.v1;
using Base.Domain;

namespace App.BLL.Mappers;

public static class WorkoutPlanMapper
{
    public static WorkoutPlanDto ToDto(WorkoutPlan entity)
    {
        return new WorkoutPlanDto
        {
            Id = entity.Id,
            WorkoutPlanName = entity.WorkoutPlanName.ToString(),
            WorkoutPlanDesc = entity.WorkoutPlanDesc?.ToString(),
            Since = entity.Since,
            Until = entity.Until,
            UserId = entity.UserId,
            CoachId = entity.CoachId
        };
    }

    public static WorkoutPlan ToEntity(WorkoutPlanDto dto, Guid userId)
    {
        return new WorkoutPlan
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            WorkoutPlanName = new LangStr(dto.WorkoutPlanName),
            WorkoutPlanDesc = dto.WorkoutPlanDesc != null ? new LangStr(dto.WorkoutPlanDesc) : null,
            Since = dto.Since,
            Until = dto.Until,
            UserId = userId,
            CoachId = dto.CoachId
        };
    }

    public static void UpdateEntity(WorkoutPlan entity, WorkoutPlanDto dto)
    {
        entity.WorkoutPlanName = new LangStr(dto.WorkoutPlanName);
        entity.WorkoutPlanDesc = dto.WorkoutPlanDesc != null ? new LangStr(dto.WorkoutPlanDesc) : null;
        entity.Since = dto.Since;
        entity.Until = dto.Until;
        entity.CoachId = dto.CoachId;
    }
}
