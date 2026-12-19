namespace api.Entities;

/// <summary>
/// A railway line, such as the Blue Line. Holds the display name and a hex
/// colour, and links to its stations through <see cref="LineStation"/>.
/// </summary>
public class Line
{
    public int Id {get; set; }
    public required string Name { get; set; }
    public required string Colour { get; set; }
    public List<LineStation> LineStations { get; set; } = new();

}
