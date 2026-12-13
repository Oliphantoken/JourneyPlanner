using api.Utils;

namespace api.Entities;

public class Facility {
    public int Id { get; set; }
    public int StationId { get; set; }
    public Station Station { get; set; } = null!;
    public FacilityType Type { get; set; }
    public int? Count { get; set; }             // null = unknown, 0 = confirmed none
    public string? LocationText { get; set; }
    public Level? FromLevel { get; set; }
    public Level? ToLevel { get; set; }
    public int? PlatformId { get; set; }
    public Platform? Platform { get; set; }
    public bool IsStepFree =>                   // Lift, Ramp, StepFreeEntrance
        Type is FacilityType.Lift or FacilityType.Ramp or FacilityType.StepFreeEntrance;
    public List<Observation> Observations { get; set; } = new();
    public List<Report> Reports { get; set; } = new();
}