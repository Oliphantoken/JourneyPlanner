using api.Entities;

namespace api.Labels;

/// <summary>
/// Turns database entities into the small input records the status service understands.
/// Enum values are converted with ToString(), so the rules never depend on entity or enum types.
/// </summary>
public static class EvidenceMapper
{
    /// <summary>
    /// Maps a facility observation to evidence, including whether the facility is present.
    /// </summary>
    /// <param name="o">The stored facility observation.</param>
    public static EvidenceInput ToEvidence(FacilityObservation o) =>
        new(o.Status.ToString(), o.Source.ToString(), AsUtc(o.CheckedAtUtc), o.Present);

    /// <summary>
    /// Maps a platform observation to evidence. Platform observations carry no Present value.
    /// </summary>
    /// <param name="o">The stored platform observation.</param>
    public static EvidenceInput ToEvidence(PlatformObservation o) =>
        new(o.Status.ToString(), o.Source.ToString(), AsUtc(o.CheckedAtUtc), null);

    /// <summary>
    /// Maps a station note to evidence. A note makes a claim about a station, not about presence.
    /// </summary>
    /// <param name="n">The stored station note.</param>
    public static EvidenceInput ToEvidence(StationNote n) =>
        new(n.Status.ToString(), n.Source.ToString(), AsUtc(n.CheckedAtUtc), null);

    /// <summary>
    /// Maps an outage report to the input the outage rules need. The note and other fields are not copied.
    /// </summary>
    /// <param name="r">The stored outage report.</param>
    public static OutageInput ToOutageInput(OutageReport r) =>
        new(r.Origin.ToString(), AsUtc(r.ReportedAtUtc), r.ResolvedAtUtc is null ? null : AsUtc(r.ResolvedAtUtc.Value));

    /// <summary>
    /// Makes sure a date is marked as UTC. An unspecified kind is treated as already UTC,
    /// because every date in the database is stored in UTC.
    /// </summary>
    /// <param name="value">The date to normalise.</param>
    public static DateTime AsUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };
}
