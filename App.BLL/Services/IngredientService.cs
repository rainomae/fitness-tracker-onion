using App.BLL.Mappers;
using App.Contracts.BLL.Services;
using App.Contracts.DAL;
using App.DTO.v1;

namespace App.BLL.Services;

public class IngredientService : IIngredientService
{
    private readonly IAppUOW _uow;

    public IngredientService(IAppUOW uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<IngredientDto>> GetAllAsync()
    {
        var entities = await _uow.Ingredients.AllAsync();
        return entities.Select(IngredientMapper.ToDto);
    }

    public async Task<int> GetActiveCountAsync()
    {
        var entities = await _uow.Ingredients.AllAsync();
        return entities.Count();
    }

    public async Task<IngredientDto?> GetByIdAsync(Guid id)
    {
        var entity = await _uow.Ingredients.FindAsync(id);
        return entity == null ? null : IngredientMapper.ToDto(entity);
    }

    public async Task<IngredientDto> CreateAsync(IngredientDto dto)
    {
        var entity = IngredientMapper.ToEntity(dto);
        _uow.Ingredients.Add(entity);
        await _uow.SaveChangesAsync();
        return IngredientMapper.ToDto(entity);
    }

    public async Task<IngredientDto> UpdateAsync(IngredientDto dto)
    {
        var entity = await _uow.Ingredients.FindAsync(dto.Id, noTracking: false);
        if (entity == null) throw new KeyNotFoundException($"Ingredient {dto.Id} not found.");
        IngredientMapper.UpdateEntity(entity, dto);
        _uow.Ingredients.Update(entity);
        await _uow.SaveChangesAsync();
        return IngredientMapper.ToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _uow.Ingredients.RemoveAsync(id);
        if (entity == null) return false;
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<IngredientLibraryDto>> GetLibraryAsync()
    {
        var entities = await _uow.Ingredients.AllAsync();
        return entities.Select(i => new IngredientLibraryDto
        {
            Id = i.Id,
            Name = i.IngredientName.ToString(),
            Kcal_100g = i.Kcal_100g,
            Protein_100g = i.Protein_100g,
            Fat_100g = i.Fat_100g,
            Carbs_100g = i.Carbs_100g
        }).ToList();
    }
}
