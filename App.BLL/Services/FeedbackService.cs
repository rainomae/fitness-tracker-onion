using App.BLL.Mappers;
using App.Contracts.BLL.Services;
using App.Contracts.DAL;
using App.DTO.v1;

namespace App.BLL.Services;

public class FeedbackService : IFeedbackService
{
    private readonly IAppUOW _uow;

    public FeedbackService(IAppUOW uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<FeedbackDto>> GetAllForUserAsync(Guid userId)
    {
        var entities = await _uow.Feedbacks.AllForUserAsync(userId);
        return entities.Select(FeedbackMapper.ToDto);
    }

    public async Task<FeedbackDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var entity = await _uow.Feedbacks.FindAsync(id);
        if (entity == null || entity.UserId != userId) return null;
        return FeedbackMapper.ToDto(entity);
    }

    public async Task<FeedbackDto> CreateAsync(FeedbackDto dto)
    {
        var entity = FeedbackMapper.ToEntity(dto);
        _uow.Feedbacks.Add(entity);
        await _uow.SaveChangesAsync();
        return FeedbackMapper.ToDto(entity);
    }

    public async Task<FeedbackDto> UpdateAsync(FeedbackDto dto)
    {
        var entity = await _uow.Feedbacks.FindAsync(dto.Id, noTracking: false);
        if (entity == null) throw new KeyNotFoundException($"Feedback {dto.Id} not found.");
        FeedbackMapper.UpdateEntity(entity, dto);
        _uow.Feedbacks.Update(entity);
        await _uow.SaveChangesAsync();
        return FeedbackMapper.ToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _uow.Feedbacks.RemoveAsync(id);
        if (entity == null) return false;
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AddCoachFeedbackAsync(Guid coachId, Guid traineeId, Guid? workoutEntryId, Guid? healthEntryId, string content)
    {
        if (string.IsNullOrWhiteSpace(content)) return false;

        var relation = await _uow.CoachTraineeRelations.GetRelationAsync(coachId, traineeId);
        if (relation == null || relation.EndTime != null || relation.DeleteTime != null) return false;

        _uow.Feedbacks.Add(new App.Domain.Feedback
        {
            Id = Guid.NewGuid(),
            CoachId = coachId,
            UserId = traineeId,
            WorkoutEntryId = workoutEntryId,
            HealthEntryId = healthEntryId,
            FeedbackContent = content,
            FeedbackTime = DateTime.UtcNow
        });
        await _uow.SaveChangesAsync();
        return true;
    }
}
