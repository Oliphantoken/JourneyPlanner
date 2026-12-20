using System.Text.Json.Serialization;

namespace api.Journeys;

/// <summary>
/// How serious a message is. Messages are shown most serious first.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum MessageSeverity
{
    /// <summary>Background information, such as a source and date.</summary>
    Info = 0,

    /// <summary>Something the traveller should check or be aware of.</summary>
    Caution = 1,

    /// <summary>A problem that affects whether the journey can be done step-free.</summary>
    Warning = 2
}

/// <summary>
/// One step of the plain-language directions.
/// </summary>
/// <param name="Order">The step's position, starting at 1.</param>
/// <param name="Kind">Whether this step is entering, riding or exiting.</param>
/// <param name="StationCode">The station the step is at, or starts at for a ride.</param>
/// <param name="Title">A short heading for the step, such as "Start at Marina".</param>
/// <param name="Text">The step in plain language, without repeating the title.</param>
public record GuideStepDTO(int Order, LegKind Kind, string StationCode, string Title, string Text);

/// <summary>
/// One message about the journey's step-free information.
/// </summary>
/// <param name="Severity">How serious the message is.</param>
/// <param name="Kind">An issue code such as UnknownEvidence, or Source, or Note. The front end can use it to pick an icon.</param>
/// <param name="StationCode">The station the message is about.</param>
/// <param name="Text">The message in plain language.</param>
public record GuideMessageDTO(MessageSeverity Severity, string Kind, string? StationCode, string Text);

/// <summary>
/// The plain-language guide for a journey: a headline, directions and messages.
/// All wording is built from data by fixed templates. Nothing in it is "accessible" or "working now".
/// </summary>
/// <param name="Headline">One sentence saying what the records support for this journey.</param>
/// <param name="Outcome">The step-free outcome. Null when step-free information was not requested.</param>
/// <param name="Label">The weakest label of the two stations. Null when step-free information was not requested.</param>
/// <param name="Steps">The directions, in order.</param>
/// <param name="Messages">The messages, most serious first.</param>
/// <param name="Disclaimer">A fixed sentence saying the information is not a live check.</param>
public record JourneyGuideDTO(
    string Headline,
    StepFreeOutcome? Outcome,
    string? Label,
    List<GuideStepDTO> Steps,
    List<GuideMessageDTO> Messages,
    string Disclaimer);
