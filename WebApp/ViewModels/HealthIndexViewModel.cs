using App.DTO.v1;

namespace WebApp.ViewModels;

public class HealthIndexViewModel
{
    public decimal? CurrentWeightKg { get; set; }
    public decimal? WeightChangeSinceYesterday { get; set; }
    public decimal? LastSleepHours { get; set; }
    public decimal? AvgSleepHours { get; set; }
    public int? LastRestingHeartRate { get; set; }
    public string? LastMood { get; set; }

    public List<HealthEntryDto> RecentEntries { get; set; } = new();

    public string? Search { get; set; }
    public string? DateFrom { get; set; }
    public string? DateTo { get; set; }
}
