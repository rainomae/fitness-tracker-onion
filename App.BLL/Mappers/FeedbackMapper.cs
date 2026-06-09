using App.Domain;
using App.DTO.v1;

namespace App.BLL.Mappers;

public static class FeedbackMapper
{
    public static FeedbackDto ToDto(Feedback entity)
    {
        return new FeedbackDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            CoachId = entity.CoachId,
            WorkoutEntryId = entity.WorkoutEntryId,
            MealEntryId = entity.MealEntryId,
            HealthEntryId = entity.HealthEntryId,
            FeedbackContent = entity.FeedbackContent,
            FeedbackTime = entity.FeedbackTime,
            CoachName = entity.Coach != null
                ? $"{entity.Coach.FirstName} {entity.Coach.LastName}"
                : null
        };
    }

    public static Feedback ToEntity(FeedbackDto dto)
    {
        return new Feedback
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            UserId = dto.UserId,
            CoachId = dto.CoachId,
            WorkoutEntryId = dto.WorkoutEntryId,
            MealEntryId = dto.MealEntryId,
            HealthEntryId = dto.HealthEntryId,
            FeedbackContent = dto.FeedbackContent,
            FeedbackTime = dto.FeedbackTime
        };
    }

    public static void UpdateEntity(Feedback entity, FeedbackDto dto)
    {
        entity.FeedbackContent = dto.FeedbackContent;
        entity.FeedbackTime = dto.FeedbackTime;
        entity.WorkoutEntryId = dto.WorkoutEntryId;
        entity.MealEntryId = dto.MealEntryId;
        entity.HealthEntryId = dto.HealthEntryId;
    }
}
