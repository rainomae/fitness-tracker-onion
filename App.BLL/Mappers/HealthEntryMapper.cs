using App.Domain;
using App.DTO.v1;

namespace App.BLL.Mappers;

public static class HealthEntryMapper
{
    public static HealthEntryDto ToDto(HealthEntry entity)
    {
        return new HealthEntryDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            CoachId = entity.CoachId,
            Since = entity.Since,
            BodyWeightKg = entity.BodyWeightKg,
            HoursOfSleep = entity.HoursOfSleep,
            RestingHeartRate = entity.RestingHeartRate,
            FeelingOrGoal = entity.FeelingOrGoal
        };
    }

    public static HealthEntry ToEntity(HealthEntryDto dto, Guid userId)
    {
        return new HealthEntry
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            UserId = userId,
            CoachId = dto.CoachId,
            Since = dto.Since,
            BodyWeightKg = dto.BodyWeightKg,
            HoursOfSleep = dto.HoursOfSleep,
            RestingHeartRate = dto.RestingHeartRate,
            FeelingOrGoal = dto.FeelingOrGoal
        };
    }

    public static void UpdateEntity(HealthEntry entity, HealthEntryDto dto)
    {
        entity.Since = dto.Since;
        entity.CoachId = dto.CoachId;
        entity.BodyWeightKg = dto.BodyWeightKg;
        entity.HoursOfSleep = dto.HoursOfSleep;
        entity.RestingHeartRate = dto.RestingHeartRate;
        entity.FeelingOrGoal = dto.FeelingOrGoal;
    }
}
