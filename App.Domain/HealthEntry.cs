using Base.Domain;
using App.Domain.Identity;

namespace App.Domain;

public class HealthEntry : BaseEntity
{
    public Guid UserId { get; set; }
    public AppUser? User { get; set; }

    public Guid? CoachId { get; set; }
    public AppUser? Coach { get; set; }

    public DateTime Since { get; set; }

    public decimal? BodyWeightKg { get; set; }
    public decimal? HoursOfSleep { get; set; }
    public int? RestingHeartRate { get; set; }
    public string? FeelingOrGoal { get; set; }

    public DateTime? DeleteTime { get; set; }

    public ICollection<Feedback>? Feedbacks { get; set; }
}
