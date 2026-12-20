using System.Text.Json;
using api.Entities;
using Microsoft.EntityFrameworkCore;
using api.Utils;

namespace api.Data.Seed;

/// <summary>One facility to seed, with the evidence recorded for it.</summary>
/// <param name="Type">The facility type name, such as Lift or Ramp.</param>
/// <param name="LocationText">The location wording copied from the research sheet.</param>
/// <param name="Status">The stored status: Reported or Unknown. Never Stale.</param>
/// <param name="Present">Whether the facility exists, if the evidence says so. Null otherwise.</param>
/// <param name="Note">A short note stored on the observation.</param>
public record SeedFacilityData(string Type, string LocationText, string Status, bool? Present, string? Note);

/// <summary>One station note to seed.</summary>
/// <param name="Kind">The StationNoteKind name.</param>
/// <param name="Text">The note text.</param>
/// <param name="Status">The stored status: Reported or Unknown.</param>
public record SeedNoteData(string Kind, string Text, string Status);

/// <summary>The facilities and notes for one station.</summary>
/// <param name="Code">The station code the data belongs to.</param>
/// <param name="Area">The station's area in plain words, copied from the research sheet.</param>
/// <param name="Facilities">The station's facilities.</param>
/// <param name="Notes">The station's notes.</param>
public record SeedStationData(string Code, string? Area, List<SeedFacilityData> Facilities, List<SeedNoteData> Notes);

/// <summary>The whole station data file.</summary>
/// <param name="Source">The SourceType name that applies to every record in the file.</param>
/// <param name="CheckedAtUtc">The date every record in the file was checked, in UTC.</param>
/// <param name="Stations">The per-station data.</param>
public record StationDataFile(string Source, DateTime CheckedAtUtc, List<SeedStationData> Stations);

/// <summary>
/// Loads facilities, their evidence and station notes from the research sheet.
/// Run the line seed first. Safe to run repeatedly: facilities match on station, type and location text,
/// observations on facility, source and date, and notes on station, kind and text.
/// Evidence is append-only, so an existing observation is never changed.
/// </summary>
public static class StationDataSeeder
{
    /// <summary>
    /// Seeds the station data from a JSON file inside one transaction.
    /// </summary>
    /// <param name="db">The database context.</param>
    /// <param name="path">Path to station-data.json.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <exception cref="InvalidOperationException">A station in the file is not in the database.</exception>
    public static async Task SeedAsync(AppDbContext db, string path, CancellationToken ct = default)
    {
        var json = await File.ReadAllTextAsync(path, ct);
        var data = JsonSerializer.Deserialize<StationDataFile>(
                       json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                   ?? throw new InvalidOperationException("Station data file is empty or invalid.");

        var source = Enum.Parse<SourceType>(data.Source);
        var checkedAt = DateTime.SpecifyKind(data.CheckedAtUtc, DateTimeKind.Utc);

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        foreach (var item in data.Stations)
        {
            var station = await db.Stations.FirstOrDefaultAsync(s => s.Code == item.Code, ct)
                          ?? throw new InvalidOperationException(
                              $"Station '{item.Code}' not found. Run the line seed first.");

            if (item.Area is not null && station.Area != item.Area)
                station.Area = item.Area;

            foreach (var f in item.Facilities)
            {
                var type = Enum.Parse<FacilityType>(f.Type);

                var facility = await db.Facilities.FirstOrDefaultAsync(
                    x => x.StationId == station.Id && x.Type == type && x.LocationText == f.LocationText, ct);

                if (facility is null)
                {
                    facility = new Facility { StationId = station.Id, Type = type, LocationText = f.LocationText };
                    db.Facilities.Add(facility);
                    await db.SaveChangesAsync(ct);
                }

                var exists = await db.Set<FacilityObservation>().AnyAsync(
                    o => o.FacilityId == facility.Id && o.Source == source && o.CheckedAtUtc == checkedAt, ct);

                if (!exists)
                {
                    db.Set<FacilityObservation>().Add(new FacilityObservation
                    {
                        FacilityId = facility.Id,
                        Source = source,
                        Status = Enum.Parse<BaseStatus>(f.Status),
                        CheckedAtUtc = checkedAt,
                        Present = f.Present,
                        Note = f.Note
                    });
                }
            }

            foreach (var n in item.Notes)
            {
                var kind = Enum.Parse<StationNoteKind>(n.Kind);

                var exists = await db.Set<StationNote>().AnyAsync(
                    x => x.StationId == station.Id && x.Kind == kind && x.Text == n.Text, ct);

                if (!exists)
                {
                    db.Set<StationNote>().Add(new StationNote
                    {
                        StationId = station.Id,
                        Kind = kind,
                        Text = n.Text,
                        Source = source,
                        Status = Enum.Parse<BaseStatus>(n.Status),
                        CheckedAtUtc = checkedAt
                    });
                }
            }

            await db.SaveChangesAsync(ct);
        }

        await tx.CommitAsync(ct);
    }
}
