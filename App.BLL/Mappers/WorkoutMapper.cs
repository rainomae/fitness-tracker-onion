using App.Domain;
using App.DTO.v1;
using Base.Domain;

namespace App.BLL.Mappers;

public static class WorkoutMapper
{
    public static WorkoutDto ToDto(Workout entity)
    {
        return new WorkoutDto
        {
            Id = entity.Id,
            WorkoutName = entity.WorkoutName.ToString(),
            WorkoutDesc = entity.WorkoutDesc?.ToString(),
            WorkoutType = entity.WorkoutType,
            UserId = entity.UserId,
            CoachId = entity.CoachId
        };
    }

    public static Workout ToEntity(WorkoutDto dto, Guid userId)
    {
        return new Workout
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            WorkoutName = new LangStr(dto.WorkoutName),
            WorkoutDesc = dto.WorkoutDesc != null ? new LangStr(dto.WorkoutDesc) : null,
            WorkoutType = dto.WorkoutType,
            UserId = userId,
            CoachId = dto.CoachId
        };
    }

    public static void UpdateEntity(Workout entity, WorkoutDto dto)
    {
        entity.WorkoutName = new LangStr(dto.WorkoutName);
        entity.WorkoutDesc = dto.WorkoutDesc != null ? new LangStr(dto.WorkoutDesc) : null;
        entity.WorkoutType = dto.WorkoutType;
        entity.CoachId = dto.CoachId;
    }
}
