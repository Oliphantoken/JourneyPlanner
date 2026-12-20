using api.Data;
using api.Journeys;
using api.Labels;
using Microsoft.EntityFrameworkCore;

namespace api.Endpoints;

/// <summary>
/// Journey search endpoint, at /api/journeys. Read-only.
/// Includes the step-free finding for the origin and destination stations. Also returns plain-language steps and messages.
/// </summary>
public static class JourneyEndpoints
{
    /// <summary>
    /// Registers GET /api/journeys?from={code}&amp;to={code}.
    /// </summary>
    /// <param name="app">The route builder to add the endpoint to.</param>
    /// <returns>The same route builder, so calls can be chained.</returns>
    public static IEndpointRouteBuilder MapJourneyEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/journeys").WithTags("Journeys").MapGet("/", PlanAsync);
        return app;
    }

    /// <summary>
    /// Plans a journey between two stations. Codes are case-insensitive.
    /// Returns 400 for a missing code or identical stations, and 404 for an unknown station
    /// or when no line serves both. All errors use problem details with a plain-language message.
    /// </summary>
    /// <param name="from">Origin station code.</param>
    /// <param name="to">Destination station code.</param>
    /// <param name="stepFree">Whether to include the step-free finding. Defaults to true; send false to skip it.</param>
    /// <param name="db">The database context.</param>
    /// <param name="statuses">The status service that decides every label.</param>
    /// <param name="clock">The clock, used to find outages that are still open.</param>
    /// <param name="ct">Cancellation token.</param>
    private static async Task<IResult> PlanAsync(
        string? from, string? to, bool? stepFree,
        AppDbContext db, StatusService statuses, TimeProvider clock, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
            return Problem(400, "Missing station", "Both 'from' and 'to' station codes are required.");

        var fromCode = from.Trim().ToUpper();
        var toCode = to.Trim().ToUpper();

        if (fromCode == toCode)
            return Problem(400, "Same station", "Choose two different stations.");

        var stations = await db.Stations.AsNoTracking()
            .Where(s => s.Code.ToUpper() == fromCode || s.Code.ToUpper() == toCode)
            .ToListAsync(ct);

        var fromStation = stations.FirstOrDefault(s => s.Code.ToUpper() == fromCode);
        var toStation = stations.FirstOrDefault(s => s.Code.ToUpper() == toCode);

        if (fromStation is null)
            return Problem(404, "Station not found", $"No station with code '{from}'.");
        if (toStation is null)
            return Problem(404, "Station not found", $"No station with code '{to}'.");

        var ids = new[] { fromStation.Id, toStation.Id };

        var lineIds = await db.LineStations.AsNoTracking()
            .Where(ls => ids.Contains(ls.StationId))
            .GroupBy(ls => ls.LineId)
            .Where(g => g.Count() == 2)
            .Select(g => g.Key)
            .OrderBy(id => id)
            .ToListAsync(ct);

        if (lineIds.Count == 0)
            return Problem(404, "No journey found",
                $"No line connects {fromStation.Name} and {toStation.Name}.");

        var lineId = lineIds[0];
        var line = await db.Lines.AsNoTracking().FirstAsync(l => l.Id == lineId, ct);

        var stops = await (
            from ls in db.LineStations.AsNoTracking()
            join s in db.Stations.AsNoTracking() on ls.StationId equals s.Id
            where ls.LineId == lineId
            orderby ls.Sequence
            select new LineStop(s.Code, s.Name, ls.Sequence, ls.MinutesToNext)
        ).ToListAsync(ct);

        var plan = JourneyPlanner.Plan(line.Name, line.Colour, stops, fromStation.Code, toStation.Code);
        if (stepFree == false)
            return Results.Ok(new JourneyResponseDTO(plan, null, JourneyGuideBuilder.Build(plan, null)));

        var origin = await StationDetailLoader.LoadAsync(fromStation.Code, db, statuses, clock, ct);
        var destination = await StationDetailLoader.LoadAsync(toStation.Code, db, statuses, clock, ct);

        var assessment = StepFreeAssessor.Assess(origin!, destination!);
        return Results.Ok(new JourneyResponseDTO(plan, assessment, JourneyGuideBuilder.Build(plan, assessment)));
    }

    private static IResult Problem(int status, string title, string detail) =>
        Results.Problem(title: title, detail: detail, statusCode: status);
}
