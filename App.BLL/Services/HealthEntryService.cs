using App.BLL.Mappers;
using App.Contracts.BLL.Services;
using App.Contracts.DAL;
using App.DTO.v1;

namespace App.BLL.Services;

public class HealthEntryService : IHealthEntryService
{
    private readonly IAppUOW _uow;

    public HealthEntryService(IAppUOW uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<HealthEntryDto>> GetAllForUserAsync(Guid userId)
    {
        var entities = await _uow.HealthEntries.AllAsync(userId);
        return entities.Select(HealthEntryMapper.ToDto);
    }

    public async Task<IEnumerable<HealthEntryDto>> GetFilteredForUserAsync(Guid userId, string? search, DateTime? dateFrom, DateTime? dateTo)
    {
        var entities = await _uow.HealthEntries.GetFilteredForUserAsync(userId, search, dateFrom, dateTo);
        return entities.Select(HealthEntryMapper.ToDto);
    }

    public async Task<HealthSummaryDto> GetSummaryForUserAsync(Guid userId)
    {
        var entries = (await _uow.HealthEntries.AllAsync(userId)).ToList();
        var summary = new HealthSummaryDto();
        if (entries.Count == 0) return summary;

        var latest = entries[0];
        summary.CurrentWeightKg = latest.BodyWeightKg;
        summary.LastSleepHours = latest.HoursOfSleep;
        summary.LastRestingHeartRate = latest.RestingHeartRate;
        summary.LastMood = latest.FeelingOrGoal;

        if (entries.Count > 1)
        {
            var prev = entries[1];
            if (latest.BodyWeightKg != null && prev.BodyWeightKg != null)
                summary.WeightChangeSinceYesterday = latest.BodyWeightKg - prev.BodyWeightKg;
        }

        var sleepEntries = entries.Where(e => e.HoursOfSleep != null).ToList();
        if (sleepEntries.Count > 0)
            summary.AvgSleepHours = sleepEntries.Average(e => e.HoursOfSleep!.Value);

        return summary;
    }

    public async Task<HealthEntryDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var entity = await _uow.HealthEntries.FindAsync(id);
        if (entity == null || entity.UserId != userId) return null;
        return HealthEntryMapper.ToDto(entity);
    }

    public async Task<HealthEntryDto> CreateAsync(HealthEntryDto dto, Guid userId)
    {
        var entity = HealthEntryMapper.ToEntity(dto, userId);
        _uow.HealthEntries.Add(entity);
        await _uow.SaveChangesAsync();
        return HealthEntryMapper.ToDto(entity);
    }

    public async Task<HealthEntryDto> UpdateAsync(HealthEntryDto dto, Guid userId)
    {
        var entity = await _uow.HealthEntries.FindAsync(dto.Id, noTracking: false);
        if (entity == null || entity.UserId != userId)
            throw new KeyNotFoundException($"HealthEntry {dto.Id} not found for user {userId}.");
        HealthEntryMapper.UpdateEntity(entity, dto);
        _uow.HealthEntries.Update(entity);
        await _uow.SaveChangesAsync();
        return HealthEntryMapper.ToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var entity = await _uow.HealthEntries.FindAsync(id);
        if (entity == null || entity.UserId != userId) return false;
        await _uow.HealthEntries.RemoveAsync(id);
        await _uow.SaveChangesAsync();
        return true;
    }
}
