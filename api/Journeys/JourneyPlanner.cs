namespace api.Journeys;

/// <summary>
/// Plans a journey between two stations on a single line.
/// Pure logic with no database access. On one line there are no transfers, so the journey is the
/// stations between the two ends. Times are summed only when every segment has a sourced figure.
/// </summary>
public static class JourneyPlanner
{
    /// <summary>
    /// Builds the journey from the origin to the destination.
    /// </summary>
    /// <param name="lineName">The line's name.</param>
    /// <param name="lineColour">The line's colour as a hex value.</param>
    /// <param name="lineStops">All stations on the line, in any order.</param>
    /// <param name="fromCode">The origin station code, case-insensitive.</param>
    /// <param name="toCode">The destination station code, case-insensitive.</param>
    /// <exception cref="ArgumentException">A code is not on the line, or both codes are the same.</exception>
    public static JourneyPlan Plan(
        string lineName,
        string lineColour,
        IEnumerable<LineStop> lineStops,
        string fromCode,
        string toCode)
    {
        var ordered = lineStops.OrderBy(s => s.Sequence).ToList();

        var fromIndex = ordered.FindIndex(s => SameCode(s.Code, fromCode));
        var toIndex = ordered.FindIndex(s => SameCode(s.Code, toCode));

        if (fromIndex < 0)
            throw new ArgumentException($"Station '{fromCode}' is not on {lineName}.", nameof(fromCode));
        if (toIndex < 0)
            throw new ArgumentException($"Station '{toCode}' is not on {lineName}.", nameof(toCode));
        if (fromIndex == toIndex)
            throw new ArgumentException("Origin and destination must be different stations.");

        var step = toIndex > fromIndex ? 1 : -1;
        var path = new List<LineStop>();
        for (var i = fromIndex; ; i += step)
        {
            path.Add(ordered[i]);
            if (i == toIndex) break;
        }

        var totalMinutes = SumMinutes(path);
        var stopCount = path.Count - 1;
        var origin = path[0];
        var destination = path[^1];

        var direction = step > 0
            ? $"towards {ordered[^1].Name}"
            : $"towards {ordered[0].Name}";

        var legs = new List<JourneyLeg>
        {
            new(1, LegKind.EnterStation, origin.Code, origin.Name, null, null, null, null),
            new(2, LegKind.Ride, origin.Code, origin.Name, destination.Code, destination.Name, stopCount, totalMinutes),
            new(3, LegKind.ExitStation, destination.Code, destination.Name, null, null, null, null)
        };

        return new JourneyPlan(
            lineName,
            lineColour,
            direction,
            ToRef(origin),
            ToRef(destination),
            path.Select(ToRef).ToList(),
            stopCount,
            totalMinutes,
            legs);
    }

    // MinutesToNext belongs to the station with the lower sequence of each pair,
    // so a journey in either direction uses the same figures.
    private static int? SumMinutes(List<LineStop> path)
    {
        var total = 0;
        for (var i = 0; i < path.Count - 1; i++)
        {
            var lower = path[i].Sequence < path[i + 1].Sequence ? path[i] : path[i + 1];
            if (lower.MinutesToNext is null)
                return null;
            total += lower.MinutesToNext.Value;
        }
        return total;
    }

    private static bool SameCode(string a, string b) =>
        string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

    private static StopRef ToRef(LineStop s) => new(s.Code, s.Name, s.Sequence);
}
