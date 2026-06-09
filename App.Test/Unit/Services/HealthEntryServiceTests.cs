using App.BLL.Services;
using App.Contracts.DAL;
using App.Contracts.DAL.Repositories;
using App.Domain;
using App.DTO.v1;
using Moq;

namespace App.Test.Unit.Services;

public class HealthEntryServiceTests
{
    private readonly Mock<IAppUOW> _uowMock;
    private readonly Mock<IHealthEntryRepository> _repoMock;
    private readonly HealthEntryService _service;
    private readonly Guid _userId = Guid.NewGuid();

    public HealthEntryServiceTests()
    {
        _repoMock = new Mock<IHealthEntryRepository>();
        _uowMock = new Mock<IAppUOW>();
        _uowMock.Setup(u => u.HealthEntries).Returns(_repoMock.Object);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
        _service = new HealthEntryService(_uowMock.Object);
    }

    [Fact]
    public async Task GetAllForUserAsync_ReturnsOnlyUsersEntries()
    {
        var entries = new List<HealthEntry>
        {
            new() { Id = Guid.NewGuid(), UserId = _userId, Since = DateTime.UtcNow, BodyWeightKg = 75 },
            new() { Id = Guid.NewGuid(), UserId = _userId, Since = DateTime.UtcNow, BodyWeightKg = 74.5m }
        };
        _repoMock.Setup(r => r.AllAsync(_userId)).ReturnsAsync(entries);

        var result = (await _service.GetAllForUserAsync(_userId)).ToList();

        Assert.Equal(2, result.Count);
        Assert.All(result, r => Assert.Equal(_userId, r.UserId));
    }

    [Fact]
    public async Task GetByIdAsync_WrongUser_ReturnsNull()
    {
        var entryId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var entry = new HealthEntry { Id = entryId, UserId = otherUserId, Since = DateTime.UtcNow };
        _repoMock.Setup(r => r.FindAsync(entryId, true)).ReturnsAsync(entry);

        // IDOR check: different user cannot access other user's entry
        var result = await _service.GetByIdAsync(entryId, _userId);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_CorrectUser_ReturnsDto()
    {
        var entryId = Guid.NewGuid();
        var entry = new HealthEntry { Id = entryId, UserId = _userId, Since = DateTime.UtcNow, BodyWeightKg = 80 };
        _repoMock.Setup(r => r.FindAsync(entryId, true)).ReturnsAsync(entry);

        var result = await _service.GetByIdAsync(entryId, _userId);

        Assert.NotNull(result);
        Assert.Equal(80, result.BodyWeightKg);
    }

    [Fact]
    public async Task CreateAsync_SetsUserIdAndSaves()
    {
        var dto = new HealthEntryDto { Since = DateTime.UtcNow, BodyWeightKg = 70 };
        _repoMock.Setup(r => r.Add(It.IsAny<HealthEntry>())).Returns<HealthEntry>(e => e);

        var result = await _service.CreateAsync(dto, _userId);

        _repoMock.Verify(r => r.Add(It.Is<HealthEntry>(e => e.UserId == _userId)), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        Assert.Equal(_userId, result.UserId);
    }

    [Fact]
    public async Task UpdateAsync_WrongUser_ThrowsKeyNotFoundException()
    {
        var entryId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var entry = new HealthEntry { Id = entryId, UserId = otherUserId, Since = DateTime.UtcNow };
        _repoMock.Setup(r => r.FindAsync(entryId, false)).ReturnsAsync(entry);

        var dto = new HealthEntryDto { Id = entryId, Since = DateTime.UtcNow };

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateAsync(dto, _userId));
    }

    [Fact]
    public async Task DeleteAsync_WrongUser_ReturnsFalse()
    {
        var entryId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var entry = new HealthEntry { Id = entryId, UserId = otherUserId, Since = DateTime.UtcNow };
        _repoMock.Setup(r => r.FindAsync(entryId, true)).ReturnsAsync(entry);

        var result = await _service.DeleteAsync(entryId, _userId);

        Assert.False(result);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_CorrectUser_ReturnsTrueAndSaves()
    {
        var entryId = Guid.NewGuid();
        var entry = new HealthEntry { Id = entryId, UserId = _userId, Since = DateTime.UtcNow };
        _repoMock.Setup(r => r.FindAsync(entryId, true)).ReturnsAsync(entry);
        _repoMock.Setup(r => r.RemoveAsync(entryId)).ReturnsAsync(entry);

        var result = await _service.DeleteAsync(entryId, _userId);

        Assert.True(result);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}
