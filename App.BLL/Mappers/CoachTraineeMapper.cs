using App.Domain;
using App.DTO.v1;

namespace App.BLL.Mappers;

public static class CoachTraineeMapper
{
    public static CoachTraineeRelationDto ToDto(CoachTraineeRelation entity)
    {
        return new CoachTraineeRelationDto
        {
            Id = entity.Id,
            CoachId = entity.CoachId,
            CoachName = entity.Coach != null
                ? $"{entity.Coach.FirstName} {entity.Coach.LastName}"
                : null,
            CoachEmail = entity.Coach?.Email,
            TraineeId = entity.TraineeId,
            TraineeName = entity.Trainee != null
                ? $"{entity.Trainee.FirstName} {entity.Trainee.LastName}"
                : null,
            TraineeEmail = entity.Trainee?.Email,
            StartTime = entity.StartTime,
            EndTime = entity.EndTime,
            IsAccepted = entity.IsAccepted
        };
    }

    public static CoachTraineeRelation ToEntity(CoachTraineeRelationDto dto)
    {
        return new CoachTraineeRelation
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            CoachId = dto.CoachId,
            TraineeId = dto.TraineeId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            IsAccepted = dto.IsAccepted
        };
    }

    public static void UpdateEntity(CoachTraineeRelation entity, CoachTraineeRelationDto dto)
    {
        entity.StartTime = dto.StartTime;
        entity.EndTime = dto.EndTime;
        entity.IsAccepted = dto.IsAccepted;
    }
}
