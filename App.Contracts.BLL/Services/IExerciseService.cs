using App.DTO.v1;

namespace App.Contracts.BLL.Services;

public interface IExerciseService
{
    Task<IEnumerable<ExerciseDto>> GetAllAsync();
    Task<int> GetActiveCountAsync();
    Task<ExerciseDto?> GetByIdAsync(Guid id);
    Task<ExerciseDto> CreateAsync(ExerciseDto dto);
    Task<ExerciseDto> UpdateAsync(ExerciseDto dto);
    Task<bool> DeleteAsync(Guid id);
    Task<IEnumerable<ExerciseLibraryDto>> GetLibraryAsync();
}
