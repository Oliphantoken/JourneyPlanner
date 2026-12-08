namespace api.Entities;

public class LineStation {
    public int LineId { get; set; }
    public int StationId { get; set; }
    public int Sequence { get; set; }
    public int MinutesToNext { get; set; }
}
