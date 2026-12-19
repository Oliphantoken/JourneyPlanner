using System.Text.Json.Serialization;

namespace api.Journeys;

/// <summary>
/// A station's place on a line, as the journey planner needs it. Built from LineStation and Station rows.
/// </summary>
/// <param name="Code">The station's permanent short code.</param>
/// <param name="Name">The station's display name.</param>
/// <param name="Sequence">Its position on the line, starting at 1.</param>
/// <param name="MinutesToNext">Minutes to the next station in sequence order. Null when no sourced figure exists.</param>
public record LineStop(string Code, string Name, int Sequence, int? MinutesToNext);

/// <summary>
/// A station reference in a journey response.
/// </summary>
/// <param name="Code">The station's permanent short code.</param>
/// <param name="Name">The station's display name.</param>
/// <param name="Sequence">Its position on the line.</param>
public record StopRef(string Code, string Name, int Sequence);

/// <summary>
/// The kind of leg in a journey. Returned as text.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum LegKind
{
    /// <summary>Entering the origin station and getting to the platform.</summary>
    EnterStation,

    /// <summary>Riding the train between the origin and destination stations.</summary>
    Ride,

    /// <summary>Getting from the platform out of the destination station.</summary>
    ExitStation
}

/// <summary>
/// One leg of a journey. Step-free labels are attached to the station legs in Step 14.
/// </summary>
/// <param name="Order">The leg's position in the journey, starting at 1.</param>
/// <param name="Kind">Whether this is entering, riding or exiting.</param>
/// <param name="StationCode">The station the leg starts at, or the only station for enter and exit legs.</param>
/// <param name="StationName">That station's display name.</param>
/// <param name="ToStationCode">The destination code for a ride leg. Null for station legs.</param>
/// <param name="ToStationName">The destination name for a ride leg. Null for station legs.</param>
/// <param name="StopCount">Number of stops travelled on a ride leg. Null for station legs.</param>
/// <param name="Minutes">Minutes on a ride leg. Null for station legs, or when any sourced time is missing.</param>
public record JourneyLeg(
    int Order,
    LegKind Kind,
    string StationCode,
    string StationName,
    string? ToStationCode,
    string? ToStationName,
    int? StopCount,
    int? Minutes);

/// <summary>
/// A planned journey between two stations on one line.
/// </summary>
/// <param name="LineName">The line the journey uses.</param>
/// <param name="LineColour">The line colour as a hex value. Never the only way to tell lines apart.</param>
/// <param name="Direction">Direction of travel in plain words, such as "towards Mile 2".</param>
/// <param name="From">The origin station.</param>
/// <param name="To">The destination station.</param>
/// <param name="Stops">Every station on the way, in travel order, including both ends.</param>
/// <param name="StopCount">Number of stops travelled, which is the number of stations minus one.</param>
/// <param name="TotalMinutes">Total ride time. Null when any segment has no sourced time. It is never estimated.</param>
/// <param name="Legs">The legs in order: enter, ride, exit.</param>
public record JourneyPlan(
    string LineName,
    string LineColour,
    string Direction,
    StopRef From,
    StopRef To,
    List<StopRef> Stops,
    int StopCount,
    int? TotalMinutes,
    List<JourneyLeg> Legs);
