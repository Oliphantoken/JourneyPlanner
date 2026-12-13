using System.Globalization;

namespace api.Entities;

public class Station {
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public List<Facility> Facilities { get; set; } = new();
    public List<Platform> Platforms { get; set; } = new();
    public List<LineStation> LineStations { get; set; } = new();

}
