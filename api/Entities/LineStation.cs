namespace api.Entities;

/// <summary>
/// Join entity placing a station on a line. Records the station's position
/// along the line (<c>Sequence</c>) and the travel time to the next station
/// (<c>MinutesToNext</c>, null for the last station). Journey search uses it
/// to work out the order and length of a trip.
/// </summary>
public class LineStation {
    public int LineId { get; set; }
    public Line Line { get; set; } = null!;

    public int StationId { get; set; }
    public Station Station { get; set; } = null!;

    public int Sequence { get; set; }           // position along the line, starting at 1
    public int? MinutesToNext { get; set; }     // null for the last station
}