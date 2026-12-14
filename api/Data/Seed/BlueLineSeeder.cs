using System.Text.Json;
using api.Entities;
using Microsoft.EntityFrameworkCore;

namespace api.Data.Seed;

public record SeedLine(string Name, string Colour);
public record SeedStation(string Code, string Name);
public record SeedData(SeedLine Line, List<SeedStation> Stations);

/// <summary>
/// Loads the Blue Line structure (line, stations, order) from a JSON file.
/// Safe to run repeatedly: stations match on Code, the line on Name.
/// Seeds no facilities, platforms, observations or outage reports.
/// </summary>
public static class BlueLineSeeder
{
    public static async Task SeedAsync(AppDbContext db, string path, CancellationToken ct = default)
    {
        var json = await File.ReadAllTextAsync(path, ct);
        var data = JsonSerializer.Deserialize<SeedData>(
                       json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                   ?? throw new InvalidOperationException("Seed file is empty or invalid.");

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var line = await db.Lines.FirstOrDefaultAsync(l => l.Name == data.Line.Name, ct);
        if (line is null)
        {
            line = new Line { Name = data.Line.Name, Colour = data.Line.Colour };
            db.Lines.Add(line);
        }
        else
        {
            line.Colour = data.Line.Colour;
        }
        await db.SaveChangesAsync(ct);

        for (var i = 0; i < data.Stations.Count; i++)
        {
            var item = data.Stations[i];
            var sequence = i + 1;

            var station = await db.Stations.FirstOrDefaultAsync(s => s.Code == item.Code, ct);
            if (station is null)
            {
                station = new Station { Code = item.Code, Name = item.Name };
                db.Stations.Add(station);
            }
            else
            {
                station.Name = item.Name;
            }
            await db.SaveChangesAsync(ct);

            var link = await db.LineStations.FirstOrDefaultAsync(
                ls => ls.LineId == line.Id && ls.StationId == station.Id, ct);

            if (link is null)
            {
                db.LineStations.Add(new LineStation
                {
                    LineId = line.Id,
                    StationId = station.Id,
                    Sequence = sequence
                });
            }
            else if (link.Sequence != sequence)
            {
                throw new InvalidOperationException(
                    $"Station {item.Code} is already at sequence {link.Sequence}; the file says {sequence}. " +
                    "Reordering needs a manual migration of LineStations.");
            }
        }

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }
}
