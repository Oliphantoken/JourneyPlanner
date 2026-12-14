using api.Utils;

namespace api.Entities;

/// <summary>
/// Abstract base for a dated claim about a station feature. Holds the shared
/// fields: source, checked-at time (UTC), base status, note and evidence URL.
/// Stored in one table, with an ObservationType discriminator.
/// </summary>
public abstract class Observation
{
    public int Id { get; set; }
    public SourceType Source { get; set; }
    public DateTime CheckedAtUtc { get; set; }   // always UTC
    public BaseStatus Status { get; set; }
    public string? Note { get; set; }
    public string? EvidenceUrl { get; set; }
}