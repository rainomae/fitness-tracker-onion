namespace App.DTO.v1;

public class CoachTraineeRelationDto
{
    public Guid Id { get; set; }
    public Guid CoachId { get; set; }
    public string? CoachName { get; set; }
    public string? CoachEmail { get; set; }
    public Guid TraineeId { get; set; }
    public string? TraineeName { get; set; }
    public string? TraineeEmail { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public bool IsAccepted { get; set; }
}

public class AvailableCoachDto
{
    public Guid CoachId { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public bool IsConnected { get; set; }
    public bool IsPending { get; set; }
    public Guid? RelationId { get; set; }
}

public class CoachUserInfo
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
}
