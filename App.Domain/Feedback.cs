using Base.Domain;
using App.Domain.Identity;

namespace App.Domain;

public class Feedback : BaseEntity
{
    public Guid UserId { get; set; }
    public AppUser? User { get; set; }

    public Guid CoachId { get; set; }
    public AppUser? Coach { get; set; }

    public Guid? WorkoutEntryId { get; set; }
    public WorkoutEntry? WorkoutEntry { get; set; }

    public Guid? MealEntryId { get; set; }
    public MealEntry? MealEntry { get; set; }

    public Guid? HealthEntryId { get; set; }
    public HealthEntry? HealthEntry { get; set; }

    public string FeedbackContent { get; set; } = default!;
    public DateTime FeedbackTime { get; set; } = DateTime.UtcNow;

    public DateTime? DeleteTime { get; set; }
}
