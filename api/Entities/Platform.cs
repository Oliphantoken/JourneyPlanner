namespace api.Entities;

/// <summary>
/// A platform at a station. Stores the platform-to-train gap and step in
/// millimetres (null = unknown). Its Observations record the source and date
/// of those measurements, and deleting the platform deletes them.
/// </summary>
public class Platform
{
    public int Id { get; set; }
    public int StationId { get; set; }
    public Station Station { get; set; } = null!;
    public string Name { get; set; } = "";
    public string? Direction { get; set; }
    public int? GapMm { get; set; }     // null = unknown
    public int? StepMm { get; set; }    // null = unknown
    public List<Facility> Facilities { get; set; } = new();
    public List<PlatformObservation> Observations { get; set; } = new();
}