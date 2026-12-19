using api.Data;
using api.DTOs;
using api.Entities;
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

        var platforms = await db.Platforms.AsNoTracking()
            .Where(p => p.StationId == station.Id)
            .OrderBy(p => p.Id)
            .ToListAsync(ct);

        var facilities = await db.Facilities.AsNoTracking()
            .Where(f => f.StationId == station.Id)
            .OrderBy(f => f.Id)
            .ToListAsync(ct);

        var notes = await db.Set<StationNote>().AsNoTracking()
            .Where(n => n.StationId == station.Id)
            .OrderBy(n => n.Id)
            .ToListAsync(ct);

        var platformIds = platforms.Select(p => p.Id).ToList();
        var facilityIds = facilities.Select(f => f.Id).ToList();
        var now = clock.GetUtcNow().UtcDateTime;

        var facilityEvidence = (await db.Set<FacilityObservation>().AsNoTracking()
                .Where(o => facilityIds.Contains(o.FacilityId))
                .ToListAsync(ct))
            .ToLookup(o => o.FacilityId);

        var platformEvidence = (await db.Set<PlatformObservation>().AsNoTracking()
                .Where(o => platformIds.Contains(o.PlatformId))
                .ToListAsync(ct))
            .ToLookup(o => o.PlatformId);

        var openOutages = (await db.Set<OutageReport>().AsNoTracking()
                .Where(r => facilityIds.Contains(r.FacilityId)
                            && (r.ResolvedAtUtc == null || r.ResolvedAtUtc > now))
                .ToListAsync(ct))
            .ToLookup(r => r.FacilityId);

        var platformDTOs = platforms
            .Select(p => new PlatformDTO(
                p.Id, p.Name, p.Direction, p.GapMm, p.StepMm,
                StatusDTOMapper.ToDTO(
                    statuses.EvaluateFacility(platformEvidence[p.Id].Select(EvidenceMapper.ToEvidence)))))
            .ToList();

        var facilityDTOs = facilities
            .Select(f => new FacilityDTO(
                f.Id,
                f.Type.ToString(),
                f.Count,
                f.LocationText,
                f.FromLevel?.ToString(),
                f.ToLevel?.ToString(),
                f.PlatformId,
                StatusDTOMapper.ToDTO(
                    statuses.EvaluateFacility(facilityEvidence[f.Id].Select(EvidenceMapper.ToEvidence))),
                openOutages[f.Id]
                    .Select(r => (Report: r, Status: statuses.EvaluateOutage(EvidenceMapper.ToOutageInput(r))))
                    .Where(x => x.Status.IsOpen)
                    .OrderByDescending(x => x.Report.ReportedAtUtc)
                    .Select(x => StatusDTOMapper.ToOutageDTO(x.Report, x.Status))
                    .ToList()))
            .ToList();

        var noteDTOs = notes
            .Select(n => new StationNoteDTO(
                n.Id,
                n.Kind.ToString(),
                n.Text,
                StatusDTOMapper.ToDTO(statuses.EvaluateFacility(new[] { EvidenceMapper.ToEvidence(n) }))))
            .ToList();

        return Results.Ok(new StationDetail(
            station.Code, station.Name, lines, platformDTOs, facilityDTOs, noteDTOs));
    }
}
