namespace api.Labels;

/// <summary>The only labels the app may show. There is deliberately no bare "Accessible".</summary>
public enum StatusLabel { Verified, Reported, Stale, Unknown }

public enum StatusReason
{
    NoEvidence,
    OnlyUnknownEvidence,
    FreshVerified,
    FreshReported,
    ReportedDisagreesWithVerified,
    AllEvidenceOlderThanLimit,
    OutageOfficialOpen,
    OutageCommunityOpen,
    OutageOpenPastLimit,
    OutageResolved,
    FutureDated
}

/// <summary>
/// A stored observation, reduced to the facts the status rules need.
/// Status and Source are enum names as text, so the rules do not depend on EF entity types.
/// </summary>
/// <param name="Status">Stored status: Verified, Reported or Unknown.</param>
/// <param name="Source">Where the evidence came from, such as OfficialPage or CommunityReport.</param>
/// <param name="CheckedAtUtc">When the evidence was checked, in UTC.</param>
/// <param name="Present">Whether the facility exists, if known. Null for platform observations.</param>
public record EvidenceInput(string Status, string Source, DateTime CheckedAtUtc, bool? Present = null);

/// <summary>
/// An outage report, reduced to the facts the status rules need.
/// </summary>
/// <param name="Origin">Where the report came from, as text.</param>
/// <param name="ReportedAtUtc">When the outage was reported, in UTC.</param>
/// <param name="ResolvedAtUtc">When it was resolved. Null while the outage is open.</param>
public record OutageInput(string Origin, DateTime ReportedAtUtc, DateTime? ResolvedAtUtc);

/// <summary>
/// The label for a facility or platform, with the evidence behind it.
/// </summary>
/// <param name="Label">The label to show.</param>
/// <param name="Reason">Why this label was chosen.</param>
/// <param name="Source">Source of the evidence used. Null for Unknown.</param>
/// <param name="CheckedAtUtc">When that evidence was checked. Null for Unknown.</param>
/// <param name="Age">How old the evidence is. Kept for Stale results so the age can be shown.</param>
/// <param name="Present">The value the evidence recorded, if any.</param>
/// <param name="HasConflict">True when a newer report disagrees with the latest verified record.</param>
public record StatusResult( StatusLabel Label, StatusReason Reason, string? Source, DateTime? CheckedAtUtc,
    TimeSpan? Age, bool? Present, bool HasConflict) {
    public static StatusResult Unknown(StatusReason reason) =>
        new(StatusLabel.Unknown, reason, null, null, null, null, false);
}

/// <summary>
/// The state of an outage report after the freshness rules.
/// </summary>
/// <param name="Label">Verified, Reported or Stale. Null when resolved or ignored.</param>
/// <param name="IsOpen">True while the outage is unresolved, including stale ones.</param>
/// <param name="AffectsRouting">True only for open, non-stale outages.</param>
/// <param name="Reason">Why this result was produced.</param>
/// <param name="Age">Time since the outage was reported. Null for ignored reports.</param>
public record OutageStatus( StatusLabel? Label, bool IsOpen, bool AffectsRouting, StatusReason Reason, TimeSpan? Age);
