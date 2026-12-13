namespace api.Entities;

public class Line
{
    public int Id {get; set; }
    public required string Name { get; set; }
    public required string Colour { get; set; }
    public List<LineStation> LineStations { get; set; } = new();

}
