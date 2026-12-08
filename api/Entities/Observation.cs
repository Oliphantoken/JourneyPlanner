
using api.Utils;

namespace api.Entities;

public class Observation {
    public int Id { get; set; }
    public int FacilityId { get; set; }
    public bool? Present { get; set; }          // null = unknown
    public SourceType Source { get; set; }
    public DateTime CheckedAtUtc { get; set; }
    public BaseStatus BaseStatus { get; set; }
    public string? Note { get; set; }
    public string? EvidenceUrl { get; set; }    // page link or photo path
}
