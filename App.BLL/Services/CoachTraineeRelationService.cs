using App.BLL.Mappers;
using App.Contracts.BLL.Services;
using App.Contracts.DAL;
using App.DTO.v1;

namespace App.BLL.Services;

public class CoachTraineeRelationService : ICoachTraineeRelationService
{
    private readonly IAppUOW _uow;

    public CoachTraineeRelationService(IAppUOW uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<CoachTraineeRelationDto>> GetTraineesForCoachAsync(Guid coachId)
    {
        var entities = await _uow.CoachTraineeRelations.GetTraineesForCoachAsync(coachId);
        return entities.Select(CoachTraineeMapper.ToDto);
    }

    public async Task<CoachTraineeRelationDto?> GetCoachForTraineeAsync(Guid traineeId)
    {
        var entity = await _uow.CoachTraineeRelations.GetCoachForTraineeAsync(traineeId);
        return entity == null ? null : CoachTraineeMapper.ToDto(entity);
    }

    public async Task<IEnumerable<CoachTraineeRelationDto>> GetActiveRelationsForTraineeAsync(Guid traineeId)
    {
        var entities = await _uow.CoachTraineeRelations.GetActiveRelationsForTraineeAsync(traineeId);
        return entities.Select(CoachTraineeMapper.ToDto);
    }

    public async Task<IEnumerable<CoachTraineeRelationDto>> GetEndedRelationsForTraineeAsync(Guid traineeId)
    {
        var entities = await _uow.CoachTraineeRelations.GetEndedRelationsForTraineeAsync(traineeId);
        return entities.Select(CoachTraineeMapper.ToDto);
    }

    public async Task<IEnumerable<CoachTraineeRelationDto>> GetEndedRelationsForCoachAsync(Guid coachId)
    {
        var entities = await _uow.CoachTraineeRelations.GetEndedRelationsForCoachAsync(coachId);
        return entities.Select(CoachTraineeMapper.ToDto);
    }

    public async Task<CoachTraineeRelationDto?> GetByIdAsync(Guid id)
    {
        var entity = await _uow.CoachTraineeRelations.FindAsync(id);
        return entity == null ? null : CoachTraineeMapper.ToDto(entity);
    }

    public async Task<CoachTraineeRelationDto> CreateAsync(CoachTraineeRelationDto dto)
    {
        var entity = CoachTraineeMapper.ToEntity(dto);
        _uow.CoachTraineeRelations.Add(entity);
        await _uow.SaveChangesAsync();
        return CoachTraineeMapper.ToDto(entity);
    }

    public async Task<CoachTraineeRelationDto?> RequestCoachAsync(Guid traineeId, Guid coachId)
    {
        var existing = await _uow.CoachTraineeRelations.GetRelationAsync(coachId, traineeId);
        if (existing != null && existing.EndTime == null) return null;

        var entity = new App.Domain.CoachTraineeRelation
        {
            Id = Guid.NewGuid(),
            CoachId = coachId,
            TraineeId = traineeId,
            StartTime = DateTime.UtcNow,
            IsAccepted = false
        };
        _uow.CoachTraineeRelations.Add(entity);
        await _uow.SaveChangesAsync();
        return CoachTraineeMapper.ToDto(entity);
    }

    public async Task<bool> DisconnectAsync(Guid relationId, Guid userId)
    {
        var entity = await _uow.CoachTraineeRelations.FindAsync(relationId, noTracking: false);
        if (entity == null || entity.DeleteTime != null || entity.EndTime != null) return false;
        if (entity.TraineeId != userId && entity.CoachId != userId) return false;

        entity.EndTime = DateTime.UtcNow;
        _uow.CoachTraineeRelations.Update(entity);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<CoachTraineeRelationDto>> GetAllForAdminAsync()
    {
        var entities = await _uow.CoachTraineeRelations.GetAllForAdminAsync();
        return entities.Select(CoachTraineeMapper.ToDto);
    }

    public async Task<int> GetActiveCountAsync()
    {
        return await _uow.CoachTraineeRelations.GetActiveCountAsync();
    }

    public async Task<bool> HasActiveTraineesAsync(Guid coachId)
    {
        return await _uow.CoachTraineeRelations.HasActiveTraineesAsync(coachId);
    }

    public async Task<CoachTraineeRelationDto?> AdminAssignAsync(Guid coachId, Guid traineeId)
    {
        var existing = await _uow.CoachTraineeRelations.GetRelationAsync(coachId, traineeId);
        if (existing != null && existing.EndTime == null) return null;

        var entity = new App.Domain.CoachTraineeRelation
        {
            Id = Guid.NewGuid(),
            CoachId = coachId,
            TraineeId = traineeId,
            StartTime = DateTime.UtcNow,
            IsAccepted = true
        };
        _uow.CoachTraineeRelations.Add(entity);
        await _uow.SaveChangesAsync();
        return CoachTraineeMapper.ToDto(entity);
    }

    public async Task<bool> EndRelationAdminAsync(Guid id)
    {
        var entity = await _uow.CoachTraineeRelations.FindAsync(id, noTracking: false);
        if (entity == null || entity.DeleteTime != null || entity.EndTime != null) return false;

        entity.EndTime = DateTime.UtcNow;
        _uow.CoachTraineeRelations.Update(entity);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<CoachTraineeRelationDto>> GetCoachRelationsAsync(Guid coachId)
    {
        var entities = (await _uow.CoachTraineeRelations.GetTraineesForCoachAsync(coachId))
            .Where(r => r.DeleteTime == null && r.EndTime == null);
        return entities.Select(CoachTraineeMapper.ToDto);
    }

    public async Task<bool> AcceptByCoachAsync(Guid relationId, Guid coachId)
    {
        var entity = await _uow.CoachTraineeRelations.FindAsync(relationId, noTracking: false);
        if (entity == null || entity.CoachId != coachId || entity.DeleteTime != null || entity.EndTime != null) return false;

        entity.IsAccepted = true;
        entity.StartTime = DateTime.UtcNow;
        _uow.CoachTraineeRelations.Update(entity);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeclineByCoachAsync(Guid relationId, Guid coachId)
    {
        var entity = await _uow.CoachTraineeRelations.FindAsync(relationId, noTracking: false);
        if (entity == null || entity.CoachId != coachId || entity.DeleteTime != null || entity.EndTime != null) return false;

        entity.EndTime = DateTime.UtcNow;
        _uow.CoachTraineeRelations.Update(entity);
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsActiveCoachOfAsync(Guid coachId, Guid traineeId)
    {
        var entity = await _uow.CoachTraineeRelations.GetRelationAsync(coachId, traineeId);
        return entity != null && entity.IsAccepted && entity.EndTime == null && entity.DeleteTime == null;
    }

    public async Task<IEnumerable<AvailableCoachDto>> BuildAvailableCoachesAsync(Guid traineeId, IEnumerable<CoachUserInfo> coaches)
    {
        var relations = (await _uow.CoachTraineeRelations.GetActiveRelationsForTraineeAsync(traineeId)).ToList();
        return coaches
            .Where(c => c.Id != traineeId)
            .Select(c =>
            {
                var rel = relations.FirstOrDefault(r => r.CoachId == c.Id);
                return new AvailableCoachDto
                {
                    CoachId = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    IsConnected = rel != null && rel.IsAccepted,
                    IsPending = rel != null && !rel.IsAccepted,
                    RelationId = rel?.Id
                };
            })
            .OrderBy(c => c.LastName).ThenBy(c => c.FirstName)
            .ToList();
    }

    public async Task<CoachTraineeRelationDto> UpdateAsync(CoachTraineeRelationDto dto)
    {
        var entity = await _uow.CoachTraineeRelations.FindAsync(dto.Id, noTracking: false);
        if (entity == null) throw new KeyNotFoundException($"CoachTraineeRelation {dto.Id} not found.");
        CoachTraineeMapper.UpdateEntity(entity, dto);
        _uow.CoachTraineeRelations.Update(entity);
        await _uow.SaveChangesAsync();
        return CoachTraineeMapper.ToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _uow.CoachTraineeRelations.RemoveAsync(id);
        if (entity == null) return false;
        await _uow.SaveChangesAsync();
        return true;
    }
}
