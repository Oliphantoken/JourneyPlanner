using api.Data;
using api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace api.Endpoints;

/// <summary>
/// Read-only station endpoints, grouped under /api/stations.
/// Responses use DTOs and never expose database entities. Stations are addressed by Code, not Id.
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
    /// Returns one station with its lines, platforms and facilities.
    /// The code is matched case-insensitively. An unknown code returns 404 in problem details format,
    /// with a plain-language message.
    /// </summary>
    /// <param name="code">The station code from the URL, such as MAR or mar.</param>
    private static async Task<IResult> DetailAsync(string code, AppDbContext db, CancellationToken ct)
    {
        var normalised = code.Trim().ToUpper();

        var station = await db.Stations.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Code.ToUpper() == normalised, ct);

        if (station is null)
        {
            return Results.Problem(
                title: "Station not found",
                detail: $"No station with code '{code}'.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var lines = await (
            from ls in db.LineStations.AsNoTracking()
            join l in db.Lines.AsNoTracking() on ls.LineId equals l.Id
            where ls.StationId == station.Id
            orderby l.Name
            select new StationLineDTO(l.Name, l.Colour, ls.Sequence)
        ).ToListAsync(ct);

        var platforms = (await db.Platforms.AsNoTracking()
                .Where(p => p.StationId == station.Id)
                .OrderBy(p => p.Id)
                .ToListAsync(ct))
            .Select(p => new PlatformDTO(p.Id, p.Name, p.Direction, p.GapMm, p.StepMm))
            .ToList();

        var facilities = (await db.Facilities.AsNoTracking()
                .Where(f => f.StationId == station.Id)
                .OrderBy(f => f.Id)
                .ToListAsync(ct))
            .Select(f => new FacilityDTO(
                f.Id,
                f.Type.ToString()!,
                f.Count,
                f.LocationText,
                f.FromLevel?.ToString(),
                f.ToLevel?.ToString(),
                f.PlatformId))
            .ToList();

        return Results.Ok(new StationDetail(station.Code, station.Name, lines, platforms, facilities));
    }
}
