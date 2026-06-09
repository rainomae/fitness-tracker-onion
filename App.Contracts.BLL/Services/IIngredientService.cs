using App.DTO.v1;

namespace App.Contracts.BLL.Services;

public interface IIngredientService
{
    Task<IEnumerable<IngredientDto>> GetAllAsync();
    Task<int> GetActiveCountAsync();
    Task<IngredientDto?> GetByIdAsync(Guid id);
    Task<IngredientDto> CreateAsync(IngredientDto dto);
    Task<IngredientDto> UpdateAsync(IngredientDto dto);
    Task<bool> DeleteAsync(Guid id);
    Task<IEnumerable<IngredientLibraryDto>> GetLibraryAsync();
}
