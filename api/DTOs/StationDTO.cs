using api.Journeys;

namespace api.DTOs;

/// <summary>
/// One row of the station list: a station's position on a line, with the summary the Stations screen shows.
/// </summary>
/// <param name="Code">The station's permanent short code, used in URLs.</param>
/// <param name="Name">The station's display name.</param>
/// <param name="Sequence">Its position on the line, starting at 1.</param>
/// <param name="LineName">The name of the line.</param>
/// <param name="LineColour">The line colour as a hex value. Never the only way to tell lines apart.</param>
/// <param name="Area">The station's area in plain words, such as "CMS / Lagos Island". Null if not recorded.</param>
/// <param name="Label">Verified, Reported, Stale or Unknown: the weakest label among the station's elevators and ramps.</param>
/// <param name="Outcome">The station's step-free outcome, using the same rules as a journey.</param>
/// <param name="OpenOutageCount">How many open outage reports the station's facilities have.</param>
/// <param name="HasSampleOutage">True when any open outage is sample data. The screen must label it "Sample".</param>
public record StationListItemDTO(
    string Code,
    string Name,
    int Sequence,
    string LineName,
    string LineColour,
    string? Area,
    string Label,
    StepFreeOutcome Outcome,
    int OpenOutageCount,
    bool HasSampleOutage);

/// <summary>
/// A line that serves a station, with the station's position on it.
/// </summary>
/// <param name="Name">The line name.</param>
/// <param name="Colour">The line colour as a hex value.</param>
/// <param name="Sequence">The station's position on that line.</param>
public record StationLineDTO(string Name, string Colour, int Sequence);

/// <summary>
/// The trust label for one facility or platform, with the evidence behind it.
/// All label and reason text comes from the status service. The API adds no wording of its own.
/// </summary>
/// <param name="Label">Verified, Reported, Stale or Unknown.</param>
/// <param name="Reason">Why that label was chosen, as an enum name.</param>
/// <param name="Source">The source of the evidence used. Null when the label is Unknown.</param>
/// <param name="CheckedAtUtc">When that evidence was checked, in UTC. Null when Unknown.</param>
/// <param name="AgeHours">Age of the evidence in whole hours, rounded down. Null when Unknown.</param>
/// <param name="Present">The value the evidence recorded, if any. Always null for platforms.</param>
/// <param name="HasConflict">True when a newer report disagrees with the latest verified record.</param>
public record StatusDTO(
    string Label,
    string Reason,
    string? Source,
    DateTime? CheckedAtUtc,
    int? AgeHours,
    bool? Present,
    bool HasConflict);

/// <summary>
/// One open outage on a facility. Resolved outages are never returned, and notes are never included.
/// </summary>
/// <param name="Id">The outage report's database id.</param>
/// <param name="Label">Verified, Reported or Stale.</param>
/// <param name="Reason">Why that label was chosen, as an enum name.</param>
/// <param name="Issue">The type of problem, such as OutOfService.</param>
/// <param name="ReportedAtUtc">When the outage was reported, in UTC.</param>
/// <param name="AgeHours">Time since it was reported, in whole hours, rounded down.</param>
/// <param name="IsSample">True for sample data. The interface must label it "sample data".</param>
/// <param name="AffectsRouting">True only for open, non-stale outages.</param>
public record OutageDTO(
    int Id,
    string Label,
    string Reason,
    string Issue,
    DateTime ReportedAtUtc,
    int AgeHours,
    bool IsSample,
    bool AffectsRouting);

/// <summary>
/// A plain-language note about a station, such as an entrance note or a detour warning,
/// with its own trust label, source and age.
/// </summary>
/// <param name="Id">The note's database id.</param>
/// <param name="Kind">The note kind as text, such as EntranceNote or DetourWarning.</param>
/// <param name="Text">The note text, shown as written in the research.</param>
/// <param name="Status">The trust label for the note. Reported means it comes from a desk audit, not a live check.</param>
public record StationNoteDTO(int Id, string Kind, string Text, StatusDTO Status);

/// <summary>
/// A platform at a station, with its trust label.
/// </summary>
/// <param name="Id">The platform's database id.</param>
/// <param name="Name">The platform name, such as its number.</param>
/// <param name="Direction">The direction of travel, if known.</param>
/// <param name="GapMm">The gap between platform and train in millimetres, if known.</param>
/// <param name="StepMm">The step between platform and train in millimetres, if known.</param>
/// <param name="Status">The trust label for the platform's information. Unknown when there is no evidence.</param>
public record PlatformDTO(int Id, string Name, string? Direction, int? GapMm, int? StepMm, StatusDTO Status);

/// <summary>
/// A facility at a station, such as a lift, escalator or ramp, with its trust label and open outages.
/// </summary>
/// <param name="Id">The facility's database id.</param>
/// <param name="Type">The facility type as text.</param>
/// <param name="Count">How many of this facility exist, if known.</param>
/// <param name="LocationText">A plain-language description of where it is, if known.</param>
/// <param name="FromLevel">The level it starts from, if known.</param>
/// <param name="ToLevel">The level it reaches, if known.</param>
/// <param name="PlatformId">The platform it serves, if it belongs to one.</param>
/// <param name="Status">The trust label for the facility. Unknown when there is no evidence.</param>
/// <param name="Outages">Open outages only, newest first. Empty when there are none.</param>
public record FacilityDTO(
    int Id,
    string Type,
    int? Count,
    string? LocationText,
    string? FromLevel,
    string? ToLevel,
    int? PlatformId,
    StatusDTO Status,
    List<OutageDTO> Outages);

/// <summary>
/// Full detail for one station: its lines, platforms and facilities.
/// An empty Platforms or Facilities list means no data, which the front end must show as Unknown,
/// never as "none" or "accessible".
/// </summary>
/// <param name="Code">The station's permanent short code.</param>
/// <param name="Name">The station's display name.</param>
/// <param name="Lines">The lines that serve this station.</param>
/// <param name="Platforms">The station's platforms, each with a status label.</param>
/// <param name="Facilities">The station's facilities, each with a status label and open outages.</param>
/// <param name="Notes">The station's notes, each with its own status label.</param>
/// <param name="Area">The station's area in plain words. Null if not recorded.</param>
public record StationDetail(
    string Code,
    string Name,
    List<StationLineDTO> Lines,
    List<PlatformDTO> Platforms,
    List<FacilityDTO> Facilities,
    List<StationNoteDTO> Notes,
    string? Area = null);
