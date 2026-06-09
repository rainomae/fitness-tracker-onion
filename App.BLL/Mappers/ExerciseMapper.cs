using App.Domain;
using App.DTO.v1;
using Base.Domain;

namespace App.BLL.Mappers;

public static class ExerciseMapper
{
    public static ExerciseDto ToDto(Exercise entity)
    {
        return new ExerciseDto
        {
            Id = entity.Id,
            ExerciseName = entity.ExerciseName.ToString(),
            ExerciseType = entity.ExerciseType,
            ExerciseDesc = entity.ExerciseDesc?.ToString()
        };
    }

    public static Exercise ToEntity(ExerciseDto dto)
    {
        return new Exercise
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            ExerciseName = new LangStr(dto.ExerciseName),
            ExerciseType = dto.ExerciseType,
            ExerciseDesc = dto.ExerciseDesc != null ? new LangStr(dto.ExerciseDesc) : null
        };
    }

    public static void UpdateEntity(Exercise entity, ExerciseDto dto)
    {
        entity.ExerciseName = new LangStr(dto.ExerciseName);
        entity.ExerciseType = dto.ExerciseType;
        entity.ExerciseDesc = dto.ExerciseDesc != null ? new LangStr(dto.ExerciseDesc) : null;
    }
}
