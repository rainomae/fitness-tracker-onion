using System.ComponentModel.DataAnnotations;
using App.Domain.Identity;
using App.DTO.v1;

namespace WebApp.Areas.Admin.ViewModels;

public class AdminIndexViewModel
{
    public int ExerciseCount { get; set; }
    public int IngredientCount { get; set; }
    public int UserCount { get; set; }
    public int RelationCount { get; set; }
}

public class RelationsViewModel
{
    public List<CoachTraineeRelationDto> Relations { get; set; } = new();
    public List<AppUser> Coaches { get; set; } = new();
    public List<AppUser> Trainees { get; set; } = new();

    public IEnumerable<CoachTraineeRelationDto> Active => Relations.Where(r => r.EndTime == null);
    public IEnumerable<CoachTraineeRelationDto> Ended => Relations.Where(r => r.EndTime != null);
}

public class ExerciseFormViewModel
{
    public string NameEn { get; set; } = default!;
    public string? NameEt { get; set; }
    public string? ExerciseType { get; set; }
    public string? DescEn { get; set; }
}

public class IngredientFormViewModel
{
    public string NameEn { get; set; } = default!;
    public string? NameEt { get; set; }
    public decimal Kcal { get; set; }
    public decimal Protein { get; set; }
    public decimal Fat { get; set; }
    public decimal Carbs { get; set; }
}

public class UserWithRoleViewModel
{
    public AppUser User { get; set; } = default!;
    public string Role { get; set; } = default!;
}

public class EditUserViewModel
{
    public Guid Id { get; set; }

    [Required]
    public string FirstName { get; set; } = default!;

    [Required]
    public string LastName { get; set; } = default!;

    [Required, EmailAddress]
    public string Email { get; set; } = default!;

    [Required]
    public string Role { get; set; } = default!;
}
