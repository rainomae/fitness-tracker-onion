using App.Domain;
using App.DTO.v1;
using Base.Domain;

namespace App.BLL.Mappers;

public static class GoalMapper
{
    public static GoalDto ToDto(Goal entity)
    {
        return new GoalDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            CoachId = entity.CoachId,
            GoalName = entity.GoalName.ToString(),
            GoalDesc = entity.GoalDesc?.ToString(),
            GoalType = entity.GoalType,
            StartLine = entity.StartLine,
            Deadline = entity.Deadline,
            GoalCurrentAmount = entity.GoalCurrentAmount,
            GoalTargetAmount = entity.GoalTargetAmount,
            IsCompleted = entity.IsCompleted
        };
    }

    public static Goal ToEntity(GoalDto dto, Guid userId)
    {
        return new Goal
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            UserId = userId,
            CoachId = dto.CoachId,
            GoalName = new LangStr(dto.GoalName),
            GoalDesc = dto.GoalDesc != null ? new LangStr(dto.GoalDesc) : null,
            GoalType = dto.GoalType,
            StartLine = dto.StartLine,
            Deadline = dto.Deadline,
            GoalCurrentAmount = dto.GoalCurrentAmount,
            GoalTargetAmount = dto.GoalTargetAmount,
            IsCompleted = dto.IsCompleted
        };
    }

    public static void UpdateEntity(Goal entity, GoalDto dto)
    {
        entity.GoalName = new LangStr(dto.GoalName);
        entity.GoalDesc = dto.GoalDesc != null ? new LangStr(dto.GoalDesc) : null;
        entity.GoalType = dto.GoalType;
        entity.CoachId = dto.CoachId;
        entity.StartLine = dto.StartLine;
        entity.Deadline = dto.Deadline;
        entity.GoalCurrentAmount = dto.GoalCurrentAmount;
        entity.GoalTargetAmount = dto.GoalTargetAmount;
        entity.IsCompleted = dto.IsCompleted;
    }
}
