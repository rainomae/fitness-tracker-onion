namespace App.DTO.v1;

public class HealthEntryDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? CoachId { get; set; }
    public DateTime Since { get; set; }
    public decimal? BodyWeightKg { get; set; }
    public decimal? HoursOfSleep { get; set; }
    public int? RestingHeartRate { get; set; }
    public string? FeelingOrGoal { get; set; }
}
