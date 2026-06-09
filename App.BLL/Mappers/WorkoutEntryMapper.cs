using App.Domain;
using App.DTO.v1;

namespace App.BLL.Mappers;

public static class WorkoutEntryMapper
{
    public static WorkoutEntryDto ToDto(WorkoutEntry entity)
    {
        return new WorkoutEntryDto
        {
            Id = entity.Id,
            WorkoutId = entity.WorkoutId,
            WorkoutName = entity.Workout?.WorkoutName?.ToString(),
            UserId = entity.UserId,
            CoachId = entity.CoachId,
            Since = entity.Since,
            Notes = entity.Notes
        };
    }

    public static WorkoutEntry ToEntity(WorkoutEntryDto dto, Guid userId)
    {
        return new WorkoutEntry
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            WorkoutId = dto.WorkoutId,
            UserId = userId,
            CoachId = dto.CoachId,
            Since = dto.Since,
            Notes = dto.Notes
        };
    }

    public static void UpdateEntity(WorkoutEntry entity, WorkoutEntryDto dto)
    {
        entity.WorkoutId = dto.WorkoutId;
        entity.CoachId = dto.CoachId;
        entity.Since = dto.Since;
        entity.Notes = dto.Notes;
    }
}
