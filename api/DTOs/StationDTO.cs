namespace api.DTOs;

/// <summary>
/// A row of the station list: a station's position on a line.
/// </summary>
/// <param name="Code">The station's permanent short code, used in URLs.</param>
/// <param name="Name">The station's display name.</param>
/// <param name="Sequence">Its position on the line, starting at 1.</param>
/// <param name="LineName">The name of the line.</param>
/// <param name="LineColour">The line colour as a hex value. Never the only way to tell lines apart.</param>
public record StationListItem(string Code, string Name, int Sequence, string LineName, string LineColour);

/// <summary>
/// A line that serves a station, with the station's position on it.
/// </summary>
/// <param name="Name">The line name.</param>
/// <param name="Colour">The line colour as a hex value.</param>
/// <param name="Sequence">The station's position on that line.</param>
public record StationLineDTO(string Name, string Colour, int Sequence);

/// <summary>
/// A platform at a station.
/// </summary>
/// <param name="Id">The platform's database id.</param>
/// <param name="Name">The platform name, such as its number.</param>
/// <param name="Direction">The direction of travel, if known.</param>
/// <param name="GapMm">The gap between platform and train in millimetres, if known.</param>
/// <param name="StepMm">The step between platform and train in millimetres, if known.</param>
public record PlatformDTO(int Id, string Name, string? Direction, int? GapMm, int? StepMm);

/// <summary>
/// A facility at a station, such as a lift, escalator or ramp.
/// </summary>
/// <param name="Id">The facility's database id.</param>
/// <param name="Type">The facility type as text.</param>
/// <param name="Count">How many of this facility exist, if known.</param>
/// <param name="LocationText">A plain-language description of where it is, if known.</param>
/// <param name="FromLevel">The level it starts from, if known.</param>
/// <param name="ToLevel">The level it reaches, if known.</param>
/// <param name="PlatformId">The platform it serves, if it belongs to one.</param>
public record FacilityDTO(int Id, string Type, int? Count, string? LocationText, string? FromLevel, string? ToLevel, int? PlatformId);

/// <summary>
/// Full detail for one station: its lines, platforms and facilities.
/// An empty Platforms or Facilities list means no data, which the front end must show as Unknown,
/// never as "none" or "accessible".
/// </summary>
/// <param name="Code">The station's permanent short code.</param>
/// <param name="Name">The station's display name.</param>
/// <param name="Lines">The lines that serve this station.</param>
/// <param name="Platforms">The station's platforms.</param>
/// <param name="Facilities">The station's facilities.</param>
public record StationDetail( string Code, string Name, List<StationLineDTO> Lines, List<PlatformDTO> Platforms, List<FacilityDTO> Facilities);
