namespace api.Utils;

public enum Level { Street, Concourse, Platform }

public enum FacilityType {
    Lift, Escalator, Ramp, Stairs, Footbridge,
    StepFreeEntrance, AccessibleToilet, StaffAssistance, PlatformTrainGap
}

public enum SourceType {
    OfficialPage, SiteVisit, PhoneCall, Photo, CommunityReport
}

// Stored: only what was actually recorded. Stale is NEVER stored.
public enum BaseStatus { Verified, Reported, Unknown }

// Computed for display
public enum DisplayStatus { Verified, Reported, Stale, Unknown }
