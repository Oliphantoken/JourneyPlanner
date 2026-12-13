namespace api.Entities;

public class LineStation {
    public int LineId { get; set; }
    public Line Line { get; set; } = null!;

    public int StationId { get; set; }
    public Station Station { get; set; } = null!;

    public int Sequence { get; set; }           // position along the line, starting at 1
    public int? MinutesToNext { get; set; }     // null for the last station
}