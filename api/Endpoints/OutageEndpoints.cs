using api.Data;
using api.DTOs;
using api.Entities;
using api.Labels;
using api.Outages;
using api.Utils;
using Microsoft.EntityFrameworkCore;

namespace api.Endpoints;

/// <summary>
/// Anonymous outage reporting and the Reports list, grouped under /api/outage-reports.
/// Submissions are rate limited, collect no personal data, and are always stored with the origin CommunityReport.
/// The note a traveller writes is stored but never returned by any endpoint.
/// </summary>
public static class OutageEndpoints
{
    /// <summary>The name of the rate limit policy applied to submissions.</summary>
    public const string RateLimitPolicy = "outage-reports";

    private const int MaxListed = 100;

    private static readonly FacilityType[] ReportableTypes =
        { FacilityType.Lift, FacilityType.Ramp, FacilityType.StepFreeEntrance };

    /// <summary>
    /// Registers POST /api/outage-reports (submit a report) and GET /api/outage-reports (the open reports).
    /// </summary>
    /// <param name="app">The route builder to add the endpoints to.</param>
    /// <returns>The same route builder, so calls can be chained.</returns>
    public static IEndpointRouteBuilder MapOutageEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/outage-reports").WithTags("Outage reports");
        group.MapPost("/", ReportAsync).RequireRateLimiting(RateLimitPolicy);
        group.MapGet("/", ListAsync);
        return app;
    }

    /// <summary>
    /// Stores an anonymous report. Returns 201 with the new report, 400 with field errors,
    /// 404 when the facility does not exist, and 429 when the sender reports too often.
    /// Only elevators, ramps and step-free entrances can be reported. The server sets the time, origin and sample flag.
    /// </summary>
    /// <param name="request">What the traveller sent.</param>
    /// <param name="db">The database context.</param>
    /// <param name="statuses">The status service that computes the report's label.</param>
    /// <param name="clock">The clock used for the report time.</param>
    /// <param name="ct">Cancellation token.</param>
    private static async Task<IResult> ReportAsync(
        ReportOutageRequestDTO request, AppDbContext db, StatusService statuses, TimeProvider clock, CancellationToken ct)
    {
        var errors = OutageReportValidator.Validate(request);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(
                errors, title: "Check your report", detail: "Some details need fixing before the report can be sent.");
        }

        OutageReportValidator.TryParseIssue(request.Issue, out var issue);

        var target = await (
            from f in db.Facilities.AsNoTracking()
            join s in db.Stations.AsNoTracking() on f.StationId equals s.Id
            where f.Id == request.FacilityId
            select new { f.Type, StationCode = s.Code, StationName = s.Name }
        ).FirstOrDefaultAsync(ct);

        if (target is null)
        {
            return Results.Problem(
                title: "Facility not found",
                detail: "That facility does not exist. Choose it again from the station page.",
                statusCode: StatusCodes.Status404NotFound);
        }

        if (!ReportableTypes.Contains(target.Type))
        {
            return Results.Problem(
                title: "This facility cannot be reported",
                detail: "Reports can only be made for elevators, ramps and step-free entrances.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var note = request.Note?.Trim();
        var report = new OutageReport
        {
            FacilityId = request.FacilityId,
            Issue = issue,
            ReportedAtUtc = clock.GetUtcNow().UtcDateTime,
            Origin = SourceType.CommunityReport,
            IsSample = false,
            Note = string.IsNullOrEmpty(note) ? null : note
        };

        db.Set<OutageReport>().Add(report);
        await db.SaveChangesAsync(ct);

        var status = statuses.EvaluateOutage(EvidenceMapper.ToOutageInput(report));
        var receipt = new OutageReceiptDTO(
            StatusDTOMapper.ToOutageDTO(report, status),
            target.StationCode, target.StationName, target.Type.ToString());

        return Results.Json(receipt, statusCode: StatusCodes.Status201Created);
    }

    /// <summary>
    /// Returns open outage reports, newest first, up to 100. Resolved reports and notes are never returned.
    /// Stale reports are included and labelled Stale, so the screen can show them as needing a fresh check.
    /// </summary>
    /// <param name="station">Optional station code to filter by, not case-sensitive.</param>
    /// <param name="db">The database context.</param>
    /// <param name="statuses">The status service that computes each label.</param>
    /// <param name="clock">The clock, used to find reports that are still open.</param>
    /// <param name="ct">Cancellation token.</param>
    private static async Task<IResult> ListAsync(
        string? station, AppDbContext db, StatusService statuses, TimeProvider clock, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var code = string.IsNullOrWhiteSpace(station) ? null : station.Trim().ToUpper();

        var rows = await (
            from r in db.Set<OutageReport>().AsNoTracking()
            join f in db.Facilities.AsNoTracking() on r.FacilityId equals f.Id
            join s in db.Stations.AsNoTracking() on f.StationId equals s.Id
            where (r.ResolvedAtUtc == null || r.ResolvedAtUtc > now)
                  && (code == null || s.Code.ToUpper() == code)
            orderby r.ReportedAtUtc descending
            select new { Report = r, f.Type, f.LocationText, StationCode = s.Code, StationName = s.Name }
        ).Take(MaxListed).ToListAsync(ct);

        var items = rows
            .Select(x => new { Row = x, Status = statuses.EvaluateOutage(EvidenceMapper.ToOutageInput(x.Report)) })
            .Where(y => y.Status.IsOpen)
            .Select(y => new OutageListItemDTO(
                y.Row.Report.Id,
                y.Row.StationCode,
                y.Row.StationName,
                y.Row.Report.FacilityId,
                y.Row.Type.ToString(),
                y.Row.LocationText,
                y.Row.Report.Issue.ToString(),
                y.Status.Label!.Value.ToString(),
                y.Status.Reason.ToString(),
                y.Row.Report.Origin.ToString(),
                EvidenceMapper.AsUtc(y.Row.Report.ReportedAtUtc),
                y.Status.Age is { } age ? (int)Math.Floor(age.TotalHours) : 0,
                y.Row.Report.IsSample,
                y.Status.AffectsRouting))
            .ToList();

        return Results.Ok(items);
    }
}
