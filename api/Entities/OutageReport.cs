using api.Utils;

namespace api.Entities;

/// <summary>
/// A temporary problem with a facility, such as a broken lift.
/// Open while ResolvedAtUtc is null. Stale is computed when read, never stored.
/// Holds no personal data.
/// </summary>
public class OutageReport {
    public int Id { get; set; }

    public int FacilityId { get; set; }
    public Facility Facility { get; set; } = null!;

    public OutageIssue Issue { get; set; }
    public DateTime ReportedAtUtc { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }

    public SourceType Origin { get; set; }
    public bool IsSample { get; set; }
    public string? Note { get; set; }
}