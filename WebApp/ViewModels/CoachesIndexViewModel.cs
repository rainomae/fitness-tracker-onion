using App.DTO.v1;

namespace WebApp.ViewModels;

public class CoachesIndexViewModel
{
    public List<AvailableCoachDto> AvailableCoaches { get; set; } = new();
    public List<CoachTraineeRelationDto> MyRelations { get; set; } = new();
}
