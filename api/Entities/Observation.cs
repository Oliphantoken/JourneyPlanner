
using api.Utils;

namespace api.Entities;

/// <summary>
/// A dated claim about either a facility or a platform's gap/step. Records
/// the source, the time it was checked (UTC), and a base status. Exactly one
/// of FacilityId and PlatformId is set. Present is null when unknown and is
/// used for facilities only. New checks add a new observation rather than
/// editing an old one, so the newest wins and the history is kept. The
/// database rejects Verified observations from a source that's not OfficialPage or SiteVisit.
/// </summary>
public class Observation {
    public int Id { get; set; }
     // Exactly one of these two is set.
    public int? FacilityId { get; set; }
    public Facility? Facility { get; set; }
    public int? PlatformId { get; set; }
    public Platform? Platform { get; set; }

    public bool? Present { get; set; }          // null = unknown; facilities only
    public SourceType Source { get; set; }
    public DateTime CheckedAtUtc { get; set; }  // always UTC
    public BaseStatus Status { get; set; }
    public string? Note { get; set; }
    public string? EvidenceUrl { get; set; }
}