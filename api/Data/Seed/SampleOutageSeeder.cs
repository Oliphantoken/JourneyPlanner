using api.Entities;
using api.Utils;
using Microsoft.EntityFrameworkCore;

namespace api.Data.Seed;

/// <summary>
/// Adds one clearly marked sample outage on Marina's elevator, so the warning screens can be demonstrated.
/// It is opt-in through the setting SampleData:SeedOutages and is never real evidence.
/// Each run moves the sample's time to three hours ago, so it is always open and fresh while the setting is on.
/// While it is open, journeys from or to Marina return No suitable route, which is the intended demo behaviour.
/// </summary>
public static class SampleOutageSeeder
{
    /// <summary>
    /// Creates the sample outage, or refreshes its time if it already exists.
    /// </summary>
    /// <param name="db">The database context.</param>
    /// <param name="clock">The clock used to set the sample's time.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <exception cref="InvalidOperationException">Marina's elevator is not in the database. Run the station data seed first.</exception>
    public static async Task SeedAsync(AppDbContext db, TimeProvider clock, CancellationToken ct = default)
    {
        var facility = await (
            from f in db.Facilities
            join s in db.Stations on f.StationId equals s.Id
            where s.Code == "MAR" && f.Type == FacilityType.Lift
            select f
        ).FirstOrDefaultAsync(ct)
            ?? throw new InvalidOperationException("Marina's elevator was not found. Run the station data seed first.");

        var reportedAt = clock.GetUtcNow().UtcDateTime.AddHours(-3);

        var sample = await db.Set<OutageReport>()
            .FirstOrDefaultAsync(r => r.FacilityId == facility.Id && r.IsSample, ct);

        if (sample is null)
        {
            db.Set<OutageReport>().Add(new OutageReport
            {
                FacilityId = facility.Id,
                Issue = OutageIssue.OutOfService,
                ReportedAtUtc = reportedAt,
                Origin = SourceType.OfficialPage,
                IsSample = true
            });
        }
        else
        {
            sample.ReportedAtUtc = reportedAt;
            sample.ResolvedAtUtc = null;
        }

        await db.SaveChangesAsync(ct);
    }
}
