using api.Data;
using api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace api.Endpoints;

public static class StationEndpoints
{
    public static IEndpointRouteBuilder MapStationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/stations").WithTags("Stations");
        group.MapGet("/", ListAsync);
        group.MapGet("/{code}", DetailAsync);
        return app;
    }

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
