using api.Utils;

namespace api.Entities;

public class Facility {
    public int Id { get; set; }
    public int StationId { get; set; }
    public FacilityType Type { get; set; }
    public int? Count { get; set; }             // null = unknown, not 0
    public string? LocationText { get; set; }   // "North entrance, by ticket hall"
    public Level? FromLevel { get; set; }       // e.g. Street
    public Level? ToLevel { get; set; }         // e.g. Concourse
    public int? PlatformId { get; set; }
    public bool IsStepFree =>                   // Lift, Ramp, StepFreeEntrance
        Type is FacilityType.Lift or FacilityType.Ramp or FacilityType.StepFreeEntrance;
    public List<Observation> Observations { get; set; } = new();
    public List<Report> Reports { get; set; } = new();
}
