namespace api.DTOs;

/// <summary>
/// What a traveller sends to report a problem with a facility. There is no name, contact detail or account.
/// The origin of the report is always set by the server, never by the sender.
/// </summary>
/// <param name="FacilityId">The facility's id, taken from the station detail response.</param>
/// <param name="Issue">OutOfService, PartlyWorking or Other. Not case-sensitive.</param>
/// <param name="Note">An optional description, at most 300 characters. It is stored but never returned by the API.</param>
public record ReportOutageRequestDTO(int FacilityId, string? Issue, string? Note);

/// <summary>
/// The confirmation returned after a report is accepted.
/// </summary>
/// <param name="Outage">The new report with its computed label. A community report starts as Reported.</param>
/// <param name="StationCode">The station the facility belongs to.</param>
/// <param name="StationName">That station's display name.</param>
/// <param name="FacilityType">The facility type, such as Lift.</param>
public record OutageReceiptDTO(OutageDTO Outage, string StationCode, string StationName, string FacilityType);

/// <summary>
/// One row of the Reports list: an open outage report with where it is and how reliable it is.
/// The note is never included.
/// </summary>
/// <param name="Id">The report's database id.</param>
/// <param name="StationCode">The station code.</param>
/// <param name="StationName">The station name.</param>
/// <param name="FacilityId">The facility's id.</param>
/// <param name="FacilityType">The facility type, such as Lift.</param>
/// <param name="FacilityLocation">Where the facility is, if known.</param>
/// <param name="Issue">OutOfService, PartlyWorking or Other.</param>
/// <param name="Label">Verified, Reported or Stale, computed by the status service.</param>
/// <param name="Reason">Why that label was chosen, as an enum name.</param>
/// <param name="Source">Where the report came from, such as CommunityReport or OfficialPage.</param>
/// <param name="ReportedAtUtc">When it was reported, in UTC.</param>
/// <param name="AgeHours">Time since it was reported, in whole hours, rounded down.</param>
/// <param name="IsSample">True for sample data. The interface must label it "Sample".</param>
/// <param name="AffectsRouting">True only for open, non-stale reports.</param>
public record OutageListItemDTO(
    int Id,
    string StationCode,
    string StationName,
    int FacilityId,
    string FacilityType,
    string? FacilityLocation,
    string Issue,
    string Label,
    string Reason,
    string Source,
    DateTime ReportedAtUtc,
    int AgeHours,
    bool IsSample,
    bool AffectsRouting);
