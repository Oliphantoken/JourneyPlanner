using System.Text.Json.Serialization;
using api.DTOs;

namespace api.Journeys;

/// <summary>
/// The overall result of a step-free check. Ordered from best to worst: a journey takes the worst outcome of its stations.
/// None of these values means "accessible"; they describe what the records say and how reliable they are.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StepFreeOutcome
{
    /// <summary>Records list step-free facilities and the evidence is fresh. This is not a live confirmation.</summary>
    Documented = 0,

    /// <summary>The newest evidence is stale. The facilities must be checked before travelling.</summary>
    NeedsCheck = 1,

    /// <summary>There is no usable information. Nothing is inferred either way.</summary>
    Unknown = 2,

    /// <summary>Fresh evidence says a needed facility is not present, or an open outage affects it.</summary>
    NoSuitableRoute = 3
}

/// <summary>
/// The reason behind a finding. The plain-language wording for each code is added in the directions and messages step.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StepFreeIssueCode
{
    /// <summary>The station has no lift or ramp records at all.</summary>
    NoStepFreeFacilityData,

    /// <summary>Fresh evidence says the facility does not exist.</summary>
    FacilityNotPresent,

    /// <summary>An open, non-stale outage confirmed by an official page or a site visit. It blocks the route.</summary>
    OpenOutage,

    /// <summary>An open, non-stale community report of a problem. It is shown as a caution and never blocks the route.</summary>
    ReportedOutage,

    /// <summary>The facility's newest evidence is older than the freshness limit.</summary>
    StaleEvidence,

    /// <summary>There is no evidence for the facility, or only Unknown evidence.</summary>
    UnknownEvidence,

    /// <summary>A newer report disagrees with the latest verified record.</summary>
    ConflictingEvidence
}

/// <summary>
/// One finding about one facility.
/// </summary>
/// <param name="Code">The reason.</param>
/// <param name="FacilityType">The facility type, such as Lift or Ramp. Null for station-wide findings.</param>
/// <param name="LocationText">Where the facility is, if known.</param>
/// <param name="Source">The source of the evidence, if any.</param>
/// <param name="CheckedAtUtc">When that evidence was checked, if any.</param>
public record StepFreeIssue(
    StepFreeIssueCode Code,
    string? FacilityType,
    string? LocationText,
    string? Source,
    DateTime? CheckedAtUtc);

/// <summary>
/// A lift or ramp at a station, as listed in its records.
/// </summary>
/// <param name="Type">The facility type, such as Lift or Ramp.</param>
/// <param name="LocationText">Where it is, as written in the research. Null if unknown.</param>
/// <param name="Label">The facility's own label: Verified, Reported, Stale or Unknown.</param>
public record StepFreeFacility(string Type, string? LocationText, string Label);

/// <summary>
/// The step-free finding for one station on the journey.
/// </summary>
/// <param name="Role">Origin or Destination.</param>
/// <param name="StationCode">The station code.</param>
/// <param name="StationName">The station name.</param>
/// <param name="Outcome">The station's outcome.</param>
/// <param name="Label">Verified, Reported, Stale or Unknown: the weakest label among the station's lifts and ramps.</param>
/// <param name="Source">The source of the weakest evidence. Null when Unknown.</param>
/// <param name="CheckedAtUtc">When that evidence was checked. Null when Unknown.</param>
/// <param name="AgeHours">Age of that evidence in whole hours. Null when Unknown.</param>
/// <param name="Issues">Every finding behind the outcome. Empty when nothing needs flagging.</param>
/// <param name="Notes">The station's notes, passed through for the directions and messages.</param>
/// <param name="Facilities">The station's lifts and ramps that were assessed.</param>
public record StationAssessment(
    string Role,
    string StationCode,
    string StationName,
    StepFreeOutcome Outcome,
    string Label,
    string? Source,
    DateTime? CheckedAtUtc,
    int? AgeHours,
    List<StepFreeIssue> Issues,
    List<StationNoteDTO> Notes,
    List<StepFreeFacility> Facilities);

/// <summary>
/// The step-free finding for the whole journey.
/// Only the origin and destination stations are assessed, because on one line the intermediate stations are not entered.
/// The ride itself is not assessed.
/// </summary>
/// <param name="Outcome">The worst outcome of the two stations.</param>
/// <param name="Label">The weakest label of the two stations. Never "accessible".</param>
/// <param name="Stations">The origin finding, then the destination finding.</param>
public record StepFreeAssessment(StepFreeOutcome Outcome, string Label, List<StationAssessment> Stations);

/// <summary>
/// The journey search response.
/// </summary>
/// <param name="Plan">The planned journey.</param>
/// <param name="StepFree">The step-free finding. Null when the caller sent stepFree=false.</param>
/// <param name="Guide">Plain-language steps and messages built from the plan and the finding.</param>
public record JourneyResponseDTO(JourneyPlan Plan, StepFreeAssessment? StepFree, JourneyGuideDTO Guide);
