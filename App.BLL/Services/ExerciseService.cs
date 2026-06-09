using App.BLL.Mappers;
using App.Contracts.BLL.Services;
using App.Contracts.DAL;
using App.DTO.v1;

namespace App.BLL.Services;

public class ExerciseService : IExerciseService
{
    private readonly IAppUOW _uow;

    public ExerciseService(IAppUOW uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<ExerciseDto>> GetAllAsync()
    {
        var entities = await _uow.Exercises.AllAsync();
        return entities.Select(ExerciseMapper.ToDto);
    }

    public async Task<int> GetActiveCountAsync()
    {
        var entities = await _uow.Exercises.AllAsync();
        return entities.Count();
    }

    public async Task<ExerciseDto?> GetByIdAsync(Guid id)
    {
        var entity = await _uow.Exercises.FindAsync(id);
        return entity == null ? null : ExerciseMapper.ToDto(entity);
    }

    public async Task<ExerciseDto> CreateAsync(ExerciseDto dto)
    {
        var entity = ExerciseMapper.ToEntity(dto);
        _uow.Exercises.Add(entity);
        await _uow.SaveChangesAsync();
        return ExerciseMapper.ToDto(entity);
    }

    public async Task<ExerciseDto> UpdateAsync(ExerciseDto dto)
    {
        var entity = await _uow.Exercises.FindAsync(dto.Id, noTracking: false);
        if (entity == null) throw new KeyNotFoundException($"Exercise {dto.Id} not found.");
        ExerciseMapper.UpdateEntity(entity, dto);
        _uow.Exercises.Update(entity);
        await _uow.SaveChangesAsync();
        return ExerciseMapper.ToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _uow.Exercises.RemoveAsync(id);
        if (entity == null) return false;
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<ExerciseLibraryDto>> GetLibraryAsync()
    {
        var entities = await _uow.Exercises.AllAsync();
        return entities.Select(e => new ExerciseLibraryDto
        {
            Id = e.Id,
            Name = e.ExerciseName.ToString(),
            Type = e.ExerciseType ?? "Other"
        }).ToList();
    }
}
