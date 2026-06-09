using App.Domain;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface ICoachTraineeRelationRepository : IBaseRepository<CoachTraineeRelation, Guid>
{
    Task<CoachTraineeRelation?> GetRelationAsync(Guid coachId, Guid traineeId);
    Task<IEnumerable<CoachTraineeRelation>> GetTraineesForCoachAsync(Guid coachId);
    Task<CoachTraineeRelation?> GetCoachForTraineeAsync(Guid traineeId);
    Task<IEnumerable<CoachTraineeRelation>> GetActiveRelationsForTraineeAsync(Guid traineeId);
    Task<IEnumerable<CoachTraineeRelation>> GetEndedRelationsForTraineeAsync(Guid traineeId);
    Task<IEnumerable<CoachTraineeRelation>> GetEndedRelationsForCoachAsync(Guid coachId);
    Task<IEnumerable<CoachTraineeRelation>> GetAllForAdminAsync();
    Task<int> GetActiveCountAsync();
    Task<bool> HasActiveTraineesAsync(Guid coachId);
}
