using System;
using api.Utils;

namespace api.Entities;

public class Report {
    public int Id { get; set; }
    public int FacilityId { get; set; }
    public DateTime ReportedAtUtc { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }
    public SourceType Origin { get; set; }      // OfficialPage or CommunityReport
    public bool IsSample { get; set; }          // UI shows "sample data" badge
    public string? Note { get; set; }           // max ~200 chars, no personal data
}
