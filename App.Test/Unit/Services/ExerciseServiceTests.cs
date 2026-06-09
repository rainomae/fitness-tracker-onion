using App.BLL.Services;
using App.Contracts.DAL;
using App.Contracts.DAL.Repositories;
using App.Domain;
using App.DTO.v1;
using Base.Domain;
using Moq;

namespace App.Test.Unit.Services;

public class ExerciseServiceTests
{
    private readonly Mock<IAppUOW> _uowMock;
    private readonly Mock<IExerciseRepository> _repoMock;
    private readonly ExerciseService _service;

    public ExerciseServiceTests()
    {
        _repoMock = new Mock<IExerciseRepository>();
        _uowMock = new Mock<IAppUOW>();
        _uowMock.Setup(u => u.Exercises).Returns(_repoMock.Object);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
        _service = new ExerciseService(_uowMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllExercises()
    {
        var exercises = new List<Exercise>
        {
            new() { Id = Guid.NewGuid(), ExerciseName = new LangStr("Bench Press"), ExerciseType = "Chest" },
            new() { Id = Guid.NewGuid(), ExerciseName = new LangStr("Squat"), ExerciseType = "Legs" }
        };
        _repoMock.Setup(r => r.AllAsync(It.IsAny<string?>())).ReturnsAsync(exercises);

        var result = (await _service.GetAllAsync()).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal("Bench Press", result[0].ExerciseName);
        Assert.Equal("Squat", result[1].ExerciseName);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsDto()
    {
        var id = Guid.NewGuid();
        var exercise = new Exercise { Id = id, ExerciseName = new LangStr("Deadlift"), ExerciseType = "Back" };
        _repoMock.Setup(r => r.FindAsync(id, true)).ReturnsAsync(exercise);

        var result = await _service.GetByIdAsync(id);

        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal("Deadlift", result.ExerciseName);
    }

    [Fact]
    public async Task GetByIdAsync_NotFound_ReturnsNull()
    {
        _repoMock.Setup(r => r.FindAsync(It.IsAny<Guid>(), true)).ReturnsAsync((Exercise?)null);

        var result = await _service.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_AddsAndSaves()
    {
        var dto = new ExerciseDto { ExerciseName = "Pull-up", ExerciseType = "Back" };
        _repoMock.Setup(r => r.Add(It.IsAny<Exercise>())).Returns<Exercise>(e => e);

        var result = await _service.CreateAsync(dto);

        _repoMock.Verify(r => r.Add(It.IsAny<Exercise>()), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        Assert.Equal("Pull-up", result.ExerciseName);
    }

    [Fact]
    public async Task UpdateAsync_ExistingEntity_UpdatesAndSaves()
    {
        var id = Guid.NewGuid();
        var existing = new Exercise { Id = id, ExerciseName = new LangStr("Old Name"), ExerciseType = "Old" };
        _repoMock.Setup(r => r.FindAsync(id, false)).ReturnsAsync(existing);
        _repoMock.Setup(r => r.Update(It.IsAny<Exercise>())).Returns<Exercise>(e => e);

        var dto = new ExerciseDto { Id = id, ExerciseName = "New Name", ExerciseType = "New Type" };
        var result = await _service.UpdateAsync(dto);

        _repoMock.Verify(r => r.Update(It.IsAny<Exercise>()), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        Assert.Equal("New Name", result.ExerciseName);
    }

    [Fact]
    public async Task UpdateAsync_NotFound_ThrowsKeyNotFoundException()
    {
        _repoMock.Setup(r => r.FindAsync(It.IsAny<Guid>(), false)).ReturnsAsync((Exercise?)null);

        var dto = new ExerciseDto { Id = Guid.NewGuid(), ExerciseName = "X" };

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateAsync(dto));
    }

    [Fact]
    public async Task DeleteAsync_ExistingEntity_SoftDeletesAndReturnsTrue()
    {
        var id = Guid.NewGuid();
        var existing = new Exercise { Id = id, ExerciseName = new LangStr("Push-up") };
        _repoMock.Setup(r => r.RemoveAsync(id)).ReturnsAsync(existing);

        var result = await _service.DeleteAsync(id);

        Assert.True(result);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NotFound_ReturnsFalse()
    {
        _repoMock.Setup(r => r.RemoveAsync(It.IsAny<Guid>())).ReturnsAsync((Exercise?)null);

        var result = await _service.DeleteAsync(Guid.NewGuid());

        Assert.False(result);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }
}
