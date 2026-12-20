using api.Data;
using api.DTOs;
using api.Entities;
using api.Labels;
using Microsoft.EntityFrameworkCore;

namespace api.Endpoints;

/// <summary>
/// Loads one station's full detail, with every label computed by the status service.
/// Shared by the station endpoint and the journey endpoint, so both always show the same labels.
/// </summary>
public static class StationDetailLoader
{
    /// <summary>
    /// Loads a station's lines, platforms, facilities, open outages and notes in a fixed number of queries.
    /// The code is matched case-insensitively.
    /// </summary>
    /// <param name="code">The station code, such as MAR or mar.</param>
    /// <param name="db">The database context.</param>
    /// <param name="statuses">The status service that decides every label.</param>
    /// <param name="clock">The clock, used to find outages that are still open.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The station detail, or null when no station has that code.</returns>
    public static async Task<StationDetail?> LoadAsync(
        string code, AppDbContext db, StatusService statuses, TimeProvider clock, CancellationToken ct)
    {
        var normalised = code.Trim().ToUpper();

        var station = await db.Stations.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Code.ToUpper() == normalised, ct);

        if (station is null)
            return null;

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

        return new StationDetail(station.Code, station.Name, lines, platformDTOs, facilityDTOs, noteDTOs, station.Area);
    }
}
