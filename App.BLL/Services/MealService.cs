using App.BLL.Mappers;
using App.Contracts.BLL.Services;
using App.Contracts.DAL;
using App.DTO.v1;

namespace App.BLL.Services;

public class MealService : IMealService
{
    private readonly IAppUOW _uow;

    public MealService(IAppUOW uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<MealDto>> GetAllForUserAsync(Guid userId)
    {
        var entities = await _uow.Meals.AllAsync(userId);
        return entities.Select(MealMapper.ToDto);
    }

    public async Task<MealDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var entity = await _uow.Meals.FindAsync(id);
        if (entity == null || entity.UserId != userId) return null;
        return MealMapper.ToDto(entity);
    }

    public async Task<MealDto> CreateAsync(MealDto dto, Guid userId)
    {
        var entity = MealMapper.ToEntity(dto, userId);
        _uow.Meals.Add(entity);
        await _uow.SaveChangesAsync();
        return MealMapper.ToDto(entity);
    }

    public async Task<MealDto> UpdateAsync(MealDto dto, Guid userId)
    {
        var entity = await _uow.Meals.FindAsync(dto.Id, noTracking: false);
        if (entity == null || entity.UserId != userId)
            throw new KeyNotFoundException($"Meal {dto.Id} not found for user {userId}.");
        MealMapper.UpdateEntity(entity, dto);
        _uow.Meals.Update(entity);
        await _uow.SaveChangesAsync();
        return MealMapper.ToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var entity = await _uow.Meals.FindAsync(id);
        if (entity == null || entity.UserId != userId) return false;
        await _uow.Meals.RemoveAsync(id);
        await _uow.SaveChangesAsync();
        return true;
    }
}
