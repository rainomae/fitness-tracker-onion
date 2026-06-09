using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class CoachTraineeRelationRepository : BaseEntityRepository<CoachTraineeRelation, Guid, AppDbContext>, ICoachTraineeRelationRepository
{
    public CoachTraineeRelationRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<CoachTraineeRelation?> GetRelationAsync(Guid coachId, Guid traineeId)
    {
        return await GetQuery()
            .Where(r => r.DeleteTime == null && r.CoachId == coachId && r.TraineeId == traineeId)
            .Include(r => r.Coach)
            .Include(r => r.Trainee)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<CoachTraineeRelation>> GetTraineesForCoachAsync(Guid coachId)
    {
        return await GetQuery()
            .Where(r => r.DeleteTime == null && r.CoachId == coachId)
            .Include(r => r.Trainee)
            .ToListAsync();
    }

    public async Task<CoachTraineeRelation?> GetCoachForTraineeAsync(Guid traineeId)
    {
        return await GetQuery()
            .Where(r => r.DeleteTime == null && r.TraineeId == traineeId && r.IsAccepted)
            .Include(r => r.Coach)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<CoachTraineeRelation>> GetActiveRelationsForTraineeAsync(Guid traineeId)
    {
        return await GetQuery()
            .Where(r => r.DeleteTime == null && r.TraineeId == traineeId && r.EndTime == null)
            .Include(r => r.Coach)
            .ToListAsync();
    }

    public async Task<IEnumerable<CoachTraineeRelation>> GetEndedRelationsForTraineeAsync(Guid traineeId)
    {
        return await GetQuery()
            .Where(r => r.DeleteTime == null && r.TraineeId == traineeId && r.EndTime != null)
            .Include(r => r.Coach)
            .OrderByDescending(r => r.EndTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<CoachTraineeRelation>> GetEndedRelationsForCoachAsync(Guid coachId)
    {
        return await GetQuery()
            .Where(r => r.DeleteTime == null && r.CoachId == coachId && r.EndTime != null)
            .Include(r => r.Trainee)
            .OrderByDescending(r => r.EndTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<CoachTraineeRelation>> GetAllForAdminAsync()
    {
        return await GetQuery()
            .Where(r => r.DeleteTime == null)
            .Include(r => r.Coach)
            .Include(r => r.Trainee)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync();
    }

    public async Task<int> GetActiveCountAsync()
    {
        return await GetQuery()
            .Where(r => r.DeleteTime == null && r.EndTime == null)
            .CountAsync();
    }

    public async Task<bool> HasActiveTraineesAsync(Guid coachId)
    {
        return await GetQuery()
            .AnyAsync(r => r.CoachId == coachId && r.DeleteTime == null && r.EndTime == null);
    }
}
