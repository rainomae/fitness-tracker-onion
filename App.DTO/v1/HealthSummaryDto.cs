namespace App.DTO.v1;

public class HealthSummaryDto
{
    public decimal? CurrentWeightKg { get; set; }
    public decimal? WeightChangeSinceYesterday { get; set; }
    public decimal? LastSleepHours { get; set; }
    public decimal? AvgSleepHours { get; set; }
    public int? LastRestingHeartRate { get; set; }
    public string? LastMood { get; set; }
}
