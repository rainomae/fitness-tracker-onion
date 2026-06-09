using Base.Domain;
using App.Domain.Identity;

namespace App.Domain;

public class CoachTraineeRelation : BaseEntity
{
    public Guid CoachId { get; set; }
    public AppUser? Coach { get; set; }

    public Guid TraineeId { get; set; }
    public AppUser? Trainee { get; set; }

    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public DateTime? EndTime { get; set; }

    public bool IsAccepted { get; set; }

    public DateTime? DeleteTime { get; set; }
}
