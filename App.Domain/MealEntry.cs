using Base.Domain;
using App.Domain.Identity;

namespace App.Domain;

public class MealEntry : BaseEntity
{
    public Guid MealId { get; set; }
    public Meal? Meal { get; set; }

    public Guid? MealPlanId { get; set; }
    public MealPlan? MealPlan { get; set; }

    public Guid UserId { get; set; }
    public AppUser? User { get; set; }

    public Guid? CoachId { get; set; }
    public AppUser? Coach { get; set; }

    public DateTime MealEntryDate { get; set; }

    public DateTime? DeleteTime { get; set; }

    public ICollection<Feedback>? Feedbacks { get; set; }
}
