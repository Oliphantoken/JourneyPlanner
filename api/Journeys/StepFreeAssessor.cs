using api.DTOs;

namespace api.Journeys;

/// <summary>
/// Decides the step-free finding for a journey from the labels already computed for each station.
/// Pure logic with no database access and no wording of its own.
/// </summary>
/// <remarks>
/// Rules:
/// only lifts, ramps and step-free entrances count;
/// a station takes the weakest label among them (Verified, Reported, Stale, Unknown, strongest first);
/// fresh evidence that a facility is not present, or an open non-stale outage confirmed by an official page or site visit, gives NoSuitableRoute;
/// an open community report is only a caution and never blocks a route;
/// stale or unknown evidence never blocks, it asks for a check or says the information is unavailable;
/// the journey takes the worst outcome and weakest label of its origin and destination.
/// </remarks>
public static class StepFreeAssessor
{
    private static readonly string[] StepFreeTypes = { "Lift", "Ramp", "StepFreeEntrance" };
    private static readonly string[] Strongest = { "Verified", "Reported", "Stale", "Unknown" };

    /// <summary>
    /// Assesses a journey from its origin and destination station details.
    /// </summary>
    /// <param name="origin">The origin station, with labels already computed.</param>
    /// <param name="destination">The destination station, with labels already computed.</param>
    public static StepFreeAssessment Assess(StationDetail origin, StationDetail destination)
    {
        var stations = new List<StationAssessment>
        {
            AssessStation("Origin", origin),
            AssessStation("Destination", destination)
        };

        return new StepFreeAssessment(
            stations.Max(s => s.Outcome),
            WeakestLabel(stations.Select(s => s.Label)),
            stations);
    }

    /// <summary>
    /// Assesses one station on its own, using the same rules as a journey.
    /// The Stations screen uses it so a station's badge always matches what a journey would say.
    /// </summary>
    /// <param name="role">Origin, Destination, or any label for the caller's use.</param>
    /// <param name="station">The station, with labels already computed.</param>
    public static StationAssessment AssessStation(string role, StationDetail station)
    {
        var facilities = station.Facilities.Where(f => StepFreeTypes.Contains(f.Type)).ToList();

        if (facilities.Count == 0)
        {
            return new StationAssessment(
                role, station.Code, station.Name, StepFreeOutcome.Unknown, "Unknown", null, null, null,
                new List<StepFreeIssue> { new(StepFreeIssueCode.NoStepFreeFacilityData, null, null, null, null) },
                station.Notes,
                new List<StepFreeFacility>());
        }

        var issues = new List<StepFreeIssue>();
        var blocked = false;

        foreach (var f in facilities)
        {
            var s = f.Status;

            if (f.Outages.Any(o => o.AffectsRouting && o.Label == "Verified"))
            {
                blocked = true;
                issues.Add(Issue(StepFreeIssueCode.OpenOutage, f));
            }
            else if (f.Outages.Any(o => o.AffectsRouting))
            {
                issues.Add(Issue(StepFreeIssueCode.ReportedOutage, f));
            }

            if (s.Present == false && (s.Label is "Verified" or "Reported"))
            {
                blocked = true;
                issues.Add(Issue(StepFreeIssueCode.FacilityNotPresent, f));
            }

            if (s.Label == "Stale") issues.Add(Issue(StepFreeIssueCode.StaleEvidence, f));
            if (s.Label == "Unknown") issues.Add(Issue(StepFreeIssueCode.UnknownEvidence, f));
            if (s.HasConflict) issues.Add(Issue(StepFreeIssueCode.ConflictingEvidence, f));
        }

        var weakest = facilities
            .OrderByDescending(f => Rank(f.Status.Label))
            .ThenBy(f => f.Status.CheckedAtUtc ?? DateTime.MinValue)
            .First()
            .Status;

        var outcome = blocked
            ? StepFreeOutcome.NoSuitableRoute
            : weakest.Label switch
            {
                "Verified" or "Reported" => StepFreeOutcome.Documented,
                "Stale" => StepFreeOutcome.NeedsCheck,
                _ => StepFreeOutcome.Unknown
            };

        return new StationAssessment(
            role, station.Code, station.Name, outcome, weakest.Label,
            weakest.Source, weakest.CheckedAtUtc, weakest.AgeHours, issues, station.Notes,
            facilities.Select(f => new StepFreeFacility(f.Type, f.LocationText, f.Status.Label)).ToList());
    }

    private static StepFreeIssue Issue(StepFreeIssueCode code, FacilityDTO f) =>
        new(code, f.Type, f.LocationText, f.Status.Source, f.Status.CheckedAtUtc);

    private static int Rank(string label)
    {
        var i = Array.IndexOf(Strongest, label);
        return i < 0 ? Strongest.Length - 1 : i;
    }

    private static string WeakestLabel(IEnumerable<string> labels) =>
        labels.OrderByDescending(Rank).First();
}
