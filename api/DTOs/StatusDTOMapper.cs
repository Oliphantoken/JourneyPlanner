using api.Entities;
using api.Labels;

namespace api.DTOs;

/// <summary>
/// Turns status service results into API response types.
/// Labels and reasons are returned as enum names. Ages are rounded down to whole hours.
/// </summary>
public static class StatusDTOMapper
{
    /// <summary>
    /// Maps a facility or platform status result to a StatusDto.
    /// </summary>
    /// <param name="r">The result from the status service.</param>
    public static StatusDTO ToDTO(StatusResult r) =>
        new(
            r.Label.ToString(),
            r.Reason.ToString(),
            r.Source,
            r.CheckedAtUtc,
            WholeHours(r.Age),
            r.Present,
            r.HasConflict
        );

    /// <summary>
    /// Maps an open outage and its computed status to an OutageDto.
    /// Call this only for outages where the status says IsOpen, so Label and Age are present.
    /// </summary>
    /// <param name="report">The stored outage report.</param>
    /// <param name="status">The outage status from the status service.</param>
    public static OutageDTO ToOutageDTO(OutageReport report, OutageStatus status) =>
        new(
            report.Id,
            status.Label!.Value.ToString(),
            status.Reason.ToString(),
            report.Issue.ToString(),
            EvidenceMapper.AsUtc(report.ReportedAtUtc),
            WholeHours(status.Age) ?? 0,
            report.IsSample,
            status.AffectsRouting);

    private static int? WholeHours(TimeSpan? age) =>
        age is null ? null : (int)Math.Floor(age.Value.TotalHours);
}
