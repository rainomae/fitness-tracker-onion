using App.BLL.Mappers;
using App.Contracts.BLL.Services;
using App.Contracts.DAL;
using App.DTO.v1;

namespace App.BLL.Services;

public class GoalService : IGoalService
{
    private readonly IAppUOW _uow;

    public GoalService(IAppUOW uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<GoalDto>> GetAllForUserAsync(Guid userId)
    {
        var entities = await _uow.Goals.AllAsync(userId);
        return entities.Select(GoalMapper.ToDto);
    }

    public async Task<GoalSummaryDto> GetSummaryForUserAsync(Guid userId)
    {
        var goals = (await _uow.Goals.AllAsync(userId))
            .Select(GoalMapper.ToDto)
            .OrderBy(g => g.IsCompleted)
            .ThenBy(g => g.Deadline)
            .ToList();

        var summary = new GoalSummaryDto
        {
            ActiveGoals = goals.Where(g => !g.IsCompleted).ToList(),
            CompletedGoals = goals.Where(g => g.IsCompleted).ToList()
        };
        summary.ActiveCount = summary.ActiveGoals.Count;
        summary.CompletedCount = summary.CompletedGoals.Count;

        if (goals.Count > 0)
        {
            summary.AverageProgress = (int)goals.Average(g => g.IsCompleted
                ? 100m
                : (g.GoalTargetAmount > 0
                    ? Math.Min(100, g.GoalCurrentAmount / g.GoalTargetAmount * 100)
                    : 0));
        }

        return summary;
    }

    public async Task<GoalDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var entity = await _uow.Goals.FindAsync(id);
        if (entity == null || entity.UserId != userId) return null;
        return GoalMapper.ToDto(entity);
    }

    public async Task<GoalDto> CreateAsync(GoalDto dto, Guid userId)
    {
        var entity = GoalMapper.ToEntity(dto, userId);
        _uow.Goals.Add(entity);
        await _uow.SaveChangesAsync();
        return GoalMapper.ToDto(entity);
    }

    public async Task<GoalDto> UpdateAsync(GoalDto dto, Guid userId)
    {
        var entity = await _uow.Goals.FindAsync(dto.Id, noTracking: false);
        if (entity == null || entity.UserId != userId)
            throw new KeyNotFoundException($"Goal {dto.Id} not found for user {userId}.");
        GoalMapper.UpdateEntity(entity, dto);
        _uow.Goals.Update(entity);
        await _uow.SaveChangesAsync();
        return GoalMapper.ToDto(entity);
    }

    public async Task<GoalDto?> UpdateProgressAsync(Guid id, decimal currentAmount, Guid userId)
    {
        var entity = await _uow.Goals.FindAsync(id, noTracking: false);
        if (entity == null || entity.UserId != userId || entity.DeleteTime != null) return null;

        entity.GoalCurrentAmount = currentAmount;
        if (currentAmount >= entity.GoalTargetAmount)
            entity.IsCompleted = true;

        _uow.Goals.Update(entity);
        await _uow.SaveChangesAsync();
        return GoalMapper.ToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var entity = await _uow.Goals.FindAsync(id);
        if (entity == null || entity.UserId != userId) return false;
        await _uow.Goals.RemoveAsync(id);
        await _uow.SaveChangesAsync();
        return true;
    }
}
