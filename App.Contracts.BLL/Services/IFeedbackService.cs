using App.DTO.v1;

namespace App.Contracts.BLL.Services;

public interface IFeedbackService
{
    Task<IEnumerable<FeedbackDto>> GetAllForUserAsync(Guid userId);
    Task<FeedbackDto?> GetByIdAsync(Guid id, Guid userId);
    Task<FeedbackDto> CreateAsync(FeedbackDto dto);
    Task<FeedbackDto> UpdateAsync(FeedbackDto dto);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> AddCoachFeedbackAsync(Guid coachId, Guid traineeId, Guid? workoutEntryId, Guid? healthEntryId, string content);
}
