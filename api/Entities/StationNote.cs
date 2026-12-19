using api.Utils;
namespace api.Entities;

/// <summary>
/// The kind of station note. Stored as text.
/// </summary>
public enum StationNoteKind
{
    /// <summary>General information about how to get step-free access at the station.</summary>
    AccessNote,

    /// <summary>A note about the entrance, such as where the ramp is relative to the street entry.</summary>
    EntranceNote,

    /// <summary>A warning that a step-free user must take a longer or different route.</summary>
    DetourWarning,

    /// <summary>What is recorded about level boarding between platform and train.</summary>
    LevelBoarding
}

/// <summary>
/// A plain-language note about a station, with its source and date.
/// Notes keep the location-specific caveats from the research, which matter more than a generic badge.
/// Each note carries its own trust status and date, so its label is computed like any other evidence.
/// </summary>
public class StationNote
{
    /// <summary>Database id.</summary>
    public int Id { get; set; }

    /// <summary>The station the note belongs to.</summary>
    public int StationId { get; set; }

    /// <summary>The station the note belongs to.</summary>
    public Station Station { get; set; } = null!;

    /// <summary>What kind of note this is.</summary>
    public StationNoteKind Kind { get; set; }

    /// <summary>The note text, at most 500 characters. Holds no personal data.</summary>
    public string Text { get; set; } = "";

    /// <summary>Where the note came from.</summary>
    public SourceType Source { get; set; }

    /// <summary>
    /// The stored trust status. Verified is allowed only from OfficialPage or SiteVisit.
    /// Stale is never stored, because it is computed from CheckedAtUtc.
    /// </summary>
    public BaseStatus Status { get; set; }

    /// <summary>When the note's source was checked, in UTC.</summary>
    public DateTime CheckedAtUtc { get; set; }
}
