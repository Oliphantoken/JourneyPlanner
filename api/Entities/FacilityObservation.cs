namespace api.Entities;

/// <summary>
/// A claim about a facility, such as whether a lift is present. Present is
/// null when unknown.
/// </summary>
public class FacilityObservation : Observation
{
    public int FacilityId { get; set; }
    public Facility Facility { get; set; } = null!;
    public bool? Present { get; set; }           // null = unknown
}