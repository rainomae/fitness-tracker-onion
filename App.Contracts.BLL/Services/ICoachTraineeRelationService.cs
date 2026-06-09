using App.DTO.v1;

namespace App.Contracts.BLL.Services;

public interface ICoachTraineeRelationService
{
    Task<IEnumerable<CoachTraineeRelationDto>> GetTraineesForCoachAsync(Guid coachId);
    Task<CoachTraineeRelationDto?> GetCoachForTraineeAsync(Guid traineeId);
    Task<IEnumerable<CoachTraineeRelationDto>> GetActiveRelationsForTraineeAsync(Guid traineeId);
    Task<IEnumerable<CoachTraineeRelationDto>> GetEndedRelationsForTraineeAsync(Guid traineeId);
    Task<IEnumerable<CoachTraineeRelationDto>> GetEndedRelationsForCoachAsync(Guid coachId);
    Task<CoachTraineeRelationDto?> GetByIdAsync(Guid id);
    Task<CoachTraineeRelationDto> CreateAsync(CoachTraineeRelationDto dto);
    Task<CoachTraineeRelationDto?> RequestCoachAsync(Guid traineeId, Guid coachId);
    Task<bool> DisconnectAsync(Guid relationId, Guid userId);
    Task<IEnumerable<CoachTraineeRelationDto>> GetAllForAdminAsync();
    Task<int> GetActiveCountAsync();
    Task<bool> HasActiveTraineesAsync(Guid coachId);
    Task<CoachTraineeRelationDto?> AdminAssignAsync(Guid coachId, Guid traineeId);
    Task<bool> EndRelationAdminAsync(Guid id);
    Task<CoachTraineeRelationDto> UpdateAsync(CoachTraineeRelationDto dto);
    Task<bool> DeleteAsync(Guid id);
    Task<IEnumerable<CoachTraineeRelationDto>> GetCoachRelationsAsync(Guid coachId);
    Task<bool> AcceptByCoachAsync(Guid relationId, Guid coachId);
    Task<bool> DeclineByCoachAsync(Guid relationId, Guid coachId);
    Task<bool> IsActiveCoachOfAsync(Guid coachId, Guid traineeId);
    Task<IEnumerable<AvailableCoachDto>> BuildAvailableCoachesAsync(Guid traineeId, IEnumerable<CoachUserInfo> coaches);
}
