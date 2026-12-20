namespace api.Entities;

/// <summary>
/// A physical station. Holds its name and a unique short code (e.g. "BL01").
/// Owns its platforms and facilities, and belongs to one or more lines
/// through <see cref="LineStation"/>.
/// </summary>
public class Station {
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public string? Area { get; set; }
    public List<Facility> Facilities { get; set; } = new();
    public List<Platform> Platforms { get; set; } = new();
    public List<LineStation> LineStations { get; set; } = new();
    public List<StationNote> Notes { get; set; } = new();

}
