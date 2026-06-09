using App.BLL.Mappers;
using App.Domain;
using App.DTO.v1;
using Base.Domain;

namespace App.Test.Unit.Mappers;

public class ExerciseMapperTests
{
    [Fact]
    public void ToDto_MapsAllFields()
    {
        var entity = new Exercise
        {
            Id = Guid.NewGuid(),
            ExerciseName = new LangStr("Bench Press"),
            ExerciseType = "Chest",
            ExerciseDesc = new LangStr("Flat bench press")
        };

        var dto = ExerciseMapper.ToDto(entity);

        Assert.Equal(entity.Id, dto.Id);
        Assert.Equal("Bench Press", dto.ExerciseName);
        Assert.Equal("Chest", dto.ExerciseType);
        Assert.Equal("Flat bench press", dto.ExerciseDesc);
    }

    [Fact]
    public void ToDto_NullDesc_ReturnsNullDesc()
    {
        var entity = new Exercise
        {
            Id = Guid.NewGuid(),
            ExerciseName = new LangStr("Squat"),
            ExerciseType = "Legs",
            ExerciseDesc = null
        };

        var dto = ExerciseMapper.ToDto(entity);

        Assert.Null(dto.ExerciseDesc);
    }

    [Fact]
    public void ToEntity_MapsAllFields()
    {
        var dto = new ExerciseDto
        {
            Id = Guid.NewGuid(),
            ExerciseName = "Deadlift",
            ExerciseType = "Back",
            ExerciseDesc = "Romanian deadlift"
        };

        var entity = ExerciseMapper.ToEntity(dto);

        Assert.Equal(dto.Id, entity.Id);
        Assert.Equal("Deadlift", entity.ExerciseName.ToString());
        Assert.Equal("Back", entity.ExerciseType);
        Assert.Equal("Romanian deadlift", entity.ExerciseDesc!.ToString());
    }

    [Fact]
    public void ToEntity_EmptyGuid_GeneratesNewId()
    {
        var dto = new ExerciseDto
        {
            Id = Guid.Empty,
            ExerciseName = "Pull-up"
        };

        var entity = ExerciseMapper.ToEntity(dto);

        Assert.NotEqual(Guid.Empty, entity.Id);
    }

    [Fact]
    public void UpdateEntity_UpdatesAllFields()
    {
        var entity = new Exercise
        {
            ExerciseName = new LangStr("Old Name"),
            ExerciseType = "Old Type"
        };
        var dto = new ExerciseDto
        {
            ExerciseName = "New Name",
            ExerciseType = "New Type",
            ExerciseDesc = "New Desc"
        };

        ExerciseMapper.UpdateEntity(entity, dto);

        Assert.Equal("New Name", entity.ExerciseName.ToString());
        Assert.Equal("New Type", entity.ExerciseType);
        Assert.Equal("New Desc", entity.ExerciseDesc!.ToString());
    }
}
