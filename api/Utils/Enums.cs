namespace api.Utils;

/// <summary>
/// The three levels inside a station that a facility can connect:
/// street, concourse and platform.
/// </summary>
public enum Level { Street, Concourse, Platform }

/// <summary>
/// The kinds of facility recorded for a station. Lift, Ramp and
/// StepFreeEntrance can support a step-free route. Escalator, Stairs and
/// Footbridge cannot (unless a source says a footbridge has a ramp or lift).
/// AccessibleToilet and StaffAssistance are shown on the station page only
/// and are not used in routing.
/// </summary>
public enum FacilityType {
    Lift, Escalator, Ramp, Stairs, Footbridge,
    StepFreeEntrance, AccessibleToilet, StaffAssistance, PlatformTrainGap
}

/// <summary>
/// Where a piece of information came from. OfficialPage and SiteVisit can support a Verified status.
/// PhoneCall, Photo and CommunityReport can only ever be Reported.
/// </summary>
public enum SourceType {
    OfficialPage, SiteVisit, PhoneCall, Photo, CommunityReport, DeskAudit
}

/// <summary>
/// The trust label stored with an observation: Verified, Reported or Unknown.
/// Stale is deliberately not a value, because it is computed at read time by
/// comparing CheckedAtUtc with the freshness limit.
/// </summary>
public enum BaseStatus { Verified, Reported, Unknown }

// Computed for display
public enum DisplayStatus { Verified, Reported, Stale, Unknown }

public enum OutageIssue { OutOfService, PartlyWorking, Other }
