using api.Data;
using api.DTOs;
using api.Journeys;
using api.Labels;
using Microsoft.EntityFrameworkCore;

namespace api.Endpoints;

/// <summary>
/// Read-only station endpoints, grouped under /api/stations.
/// Responses use DTOs and never expose database entities. Stations are addressed by Code, not Id.
/// Labels come from the status service, and this class adds no label wording of its own.
/// </summary>
public static class StationEndpoints
{
    /// <summary>
    /// Registers GET /api/stations (the ordered list with summaries) and GET /api/stations/{code} (one station's detail).
    /// </summary>
    /// <param name="app">The route builder to add the endpoints to.</param>
    /// <returns>The same route builder, so calls can be chained.</returns>
    public static IEndpointRouteBuilder MapStationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/stations").WithTags("Stations");
        group.MapGet("/", ListAsync);
        group.MapGet("/{code}", DetailAsync);
        return app;
    }

    /// <summary>
    /// Returns every station on every line, ordered by line name and then sequence,
    /// each with its area, label, step-free outcome and open outage summary.
    /// The summary uses the same loader and rules as the station detail and journey endpoints.
    /// It loads each station separately, which is fine for a handful of stations.
    /// </summary>
    private static async Task<IResult> ListAsync(
        AppDbContext db, StatusService statuses, TimeProvider clock, CancellationToken ct)
    {
        var rows = await (
            from ls in db.LineStations.AsNoTracking()
            join l in db.Lines.AsNoTracking() on ls.LineId equals l.Id
            join s in db.Stations.AsNoTracking() on ls.StationId equals s.Id
            orderby l.Name, ls.Sequence
            select new { s.Code, s.Name, ls.Sequence, LineName = l.Name, LineColour = l.Colour, s.Area }
        ).ToListAsync(ct);

        var items = new List<StationListItemDTO>();

        foreach (var r in rows)
        {
            var detail = await StationDetailLoader.LoadAsync(r.Code, db, statuses, clock, ct);
            var assessment = StepFreeAssessor.AssessStation("Station", detail!);
            var outages = detail!.Facilities.SelectMany(f => f.Outages).ToList();

            items.Add(new StationListItemDTO(
                r.Code, r.Name, r.Sequence, r.LineName, r.LineColour, r.Area,
                assessment.Label, assessment.Outcome, outages.Count, outages.Any(o => o.IsSample)));
        }

        return Results.Ok(items);
    }

    /// <summary>
    /// Returns one station with its lines, platforms, facilities and notes.
    /// Each platform, facility and note carries a status label, and each facility carries its open outages.
    /// Observations and outages are loaded in a fixed number of queries for the whole station.
    /// The code is matched case-insensitively. An unknown code returns 404 in problem details format.
    /// </summary>
    /// <param name="code">The station code from the URL, such as MAR or mar.</param>
    /// <param name="db">The database context.</param>
    /// <param name="statuses">The status service that decides every label.</param>
    /// <param name="clock">The clock, used to find outages that are still open.</param>
    /// <param name="ct">Cancellation token.</param>
    private static async Task<IResult> DetailAsync(
        string code, AppDbContext db, StatusService statuses, TimeProvider clock, CancellationToken ct)
    {
        var detail = await StationDetailLoader.LoadAsync(code, db, statuses, clock, ct);

        return detail is null
            ? Results.Problem(
                title: "Station not found",
                detail: $"No station with code '{code}'.",
                statusCode: StatusCodes.Status404NotFound)
            : Results.Ok(detail);
    }
}
