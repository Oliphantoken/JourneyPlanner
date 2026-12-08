

namespace api.Entities;

public class Platform {
    public int Id { get; set; }
    public int StationId { get; set; }
    public string Name { get; set; } = "";
    public string? Direction { get; set; }
    public int? GapMm { get; set; }             // horizontal gap
    public int? StepMm { get; set; }            // vertical step
}
