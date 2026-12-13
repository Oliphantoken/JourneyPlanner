namespace api.Entities;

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
}