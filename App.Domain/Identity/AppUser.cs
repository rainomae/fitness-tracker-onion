using Microsoft.AspNetCore.Identity;

namespace App.Domain.Identity;

public class AppUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;

    // Navigation properties
    public ICollection<AppRefreshToken>? RefreshTokens { get; set; }
    public ICollection<CoachTraineeRelation>? TraineeRelations { get; set; }
    public ICollection<CoachTraineeRelation>? CoachRelations { get; set; }
}
