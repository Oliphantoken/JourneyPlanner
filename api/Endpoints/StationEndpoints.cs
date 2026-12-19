using api.Data;
using api.DTOs;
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
    /// Registers GET /api/stations (the ordered list) and GET /api/stations/{code} (one station's detail).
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
    /// Returns every station on every line, ordered by line name and then sequence.
    /// Read-only, so it uses no change tracking.
    /// </summary>
    private static async Task<IResult> ListAsync(AppDbContext db, CancellationToken ct)
    {
        var items = await (
            from ls in db.LineStations.AsNoTracking()
            join l in db.Lines.AsNoTracking() on ls.LineId equals l.Id
            join s in db.Stations.AsNoTracking() on ls.StationId equals s.Id
            orderby l.Name, ls.Sequence
            select new StationListItem(s.Code, s.Name, ls.Sequence, l.Name, l.Colour)
        ).ToListAsync(ct);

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
