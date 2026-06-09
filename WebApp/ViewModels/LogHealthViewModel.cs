using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels;

public class LogHealthViewModel
{
    [Required]
    public DateTime Since { get; set; } = DateTime.Today;

    [Range(20, 300)]
    public decimal? BodyWeightKg { get; set; }

    [Range(0, 24)]
    public decimal? HoursOfSleep { get; set; }

    [Range(20, 250)]
    public int? RestingHeartRate { get; set; }

    public string? FeelingOrGoal { get; set; }
}
