namespace api.DTOs;

public record StationListItem(string Code, string Name, int Sequence, string LineName, string LineColour);

public record StationLineDTO(string Name, string Colour, int Sequence);

public record PlatformDTO(int Id, string Name, string? Direction, int? GapMm, int? StepMm);

public record FacilityDTO(int Id, string Type, int? Count, string? LocationText, string? FromLevel, string? ToLevel, int? PlatformId);

/// <summary>
/// Empty Platforms or Facilities means no data, which the front end must show as Unknown.
/// </summary>
public record StationDetail( string Code, string Name, List<StationLineDTO> Lines, List<PlatformDTO> Platforms, List<FacilityDTO> Facilities);
