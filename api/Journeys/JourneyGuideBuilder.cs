using System.Globalization;
using System.Text.RegularExpressions;

namespace api.Journeys;

/// <summary>
/// Builds the plain-language directions and messages for a journey from fixed templates.
/// Pure logic. Every sentence comes from data, so nothing here can state a fact the records do not hold.
/// Never says "accessible" or "working now". A Documented outcome means "listed in station records".
/// </summary>
public static class JourneyGuideBuilder
{
    private const string Disclaimer =
        "This information comes from station records and reports, not a live check. Current operating status is not confirmed.";

    /// <summary>
    /// Builds the guide for a journey.
    /// </summary>
    /// <param name="plan">The planned journey.</param>
    /// <param name="stepFree">The step-free finding, or null when it was not requested.</param>
    public static JourneyGuideDTO Build(JourneyPlan plan, StepFreeAssessment? stepFree)
    {
        var steps = BuildSteps(plan, stepFree);

        if (stepFree is null)
        {
            return new JourneyGuideDTO(
                "Route only. Step-free information was not requested.",
                null, null, steps, new List<GuideMessageDTO>(), Disclaimer);
        }

        return new JourneyGuideDTO(
            Headline(plan, stepFree), stepFree.Outcome, stepFree.Label, steps, BuildMessages(stepFree), Disclaimer);
    }

    private static string Headline(JourneyPlan plan, StepFreeAssessment sf) => sf.Outcome switch
    {
        StepFreeOutcome.Documented =>
            $"Step-free facilities are listed in station records at {plan.From.Name} and {plan.To.Name}. Current operating status is not confirmed.",
        StepFreeOutcome.NeedsCheck =>
            "Some step-free information for this journey is out of date. Check with the station before you travel.",
        StepFreeOutcome.NoSuitableRoute =>
            $"No suitable step-free route found between {plan.From.Name} and {plan.To.Name}.",
        _ =>
            "There is not enough information to say whether this journey is step-free. We are not guessing either way."
    };

    private static List<GuideStepDTO> BuildSteps(JourneyPlan plan, StepFreeAssessment? sf)
    {
        var steps = new List<GuideStepDTO>();

        foreach (var leg in plan.Legs)
        {
            var (title, text) = leg.Kind switch
            {
                LegKind.EnterStation => (
                    $"Start at {leg.StationName}",
                    $"{AccessLine(Find(sf, "Origin"))} Then go to the platform for trains {plan.Direction}.".Trim()),
                LegKind.Ride => (
                    $"Ride the {plan.LineName}",
                    RideText(plan, leg)),
                _ => (
                    $"Exit at {leg.StationName}",
                    $"{AccessLine(Find(sf, "Destination"))} Then leave the station.".Trim())
            };

            steps.Add(new GuideStepDTO(leg.Order, leg.Kind, leg.StationCode, title, text));
        }

        return steps;
    }

    private static string RideText(JourneyPlan plan, JourneyLeg leg)
    {
        var stops = leg.StopCount ?? plan.StopCount;
        var minutes = leg.Minutes is int m ? $" ({m} minutes)" : "";
        return $"Take the {plan.LineName} {plan.Direction} for {stops} {(stops == 1 ? "stop" : "stops")} to {plan.To.Name}{minutes}. You do not need to change trains.";
    }

    private static string AccessLine(StationAssessment? s)
    {
        if (s is null) return "";

        return s.Outcome switch
        {
            StepFreeOutcome.Documented or StepFreeOutcome.NeedsCheck when s.Facilities.Count > 0 =>
                $"Listed step-free facilities: {JoinWords(s.Facilities.Select(FacilityPhrase))}.",
            StepFreeOutcome.NoSuitableRoute =>
                "Step-free access here has a reported problem. See the messages.",
            _ => "There is no reliable information on step-free access here."
        };
    }

    private static string FacilityPhrase(StepFreeFacility f) =>
        string.IsNullOrWhiteSpace(f.LocationText)
            ? Word(f.Type)
            : $"{Word(f.Type)} ({LowerFirst(f.LocationText.Trim())})";

    // The research sheet and the screens say "elevator", so the guide never says "lift".
    private static string Word(string facilityType) => facilityType switch
    {
        "Lift" => "elevator",
        "StepFreeEntrance" => "step-free entrance",
        _ => facilityType.ToLowerInvariant()
    };

    private static List<GuideMessageDTO> BuildMessages(StepFreeAssessment sf)
    {
        var messages = new List<GuideMessageDTO>();

        foreach (var s in sf.Stations)
        {
            foreach (var group in s.Issues.GroupBy(i => i.Code))
            {
                var first = group.First();
                var types = JoinWords(group.Select(i => i.FacilityType)
                    .Where(t => t is not null).Select(t => Word(t!)).Distinct());

                messages.Add(new GuideMessageDTO(
                    SeverityOf(group.Key), group.Key.ToString(), s.StationCode, IssueText(s, group.Key, types, first)));
            }

            var sourceText = s.Source is null
                ? $"{s.StationName}: {s.Label}. No source is available."
                : $"{s.StationName}: {s.Label}. Source: {Humanise(s.Source)}, checked {Date(s.CheckedAtUtc)}.";
            messages.Add(new GuideMessageDTO(MessageSeverity.Info, "Source", s.StationCode, sourceText));

            foreach (var n in s.Notes)
            {
                var trust = n.Status.Source is null
                    ? n.Status.Label
                    : $"{n.Status.Label}; {Humanise(n.Status.Source)}, {Date(n.Status.CheckedAtUtc)}";

                messages.Add(new GuideMessageDTO(
                    n.Kind == "DetourWarning" ? MessageSeverity.Caution : MessageSeverity.Info,
                    "Note", s.StationCode, $"{s.StationName}: {n.Text} ({trust})"));
            }
        }

        return messages.OrderByDescending(m => m.Severity).ToList();
    }

    private static MessageSeverity SeverityOf(StepFreeIssueCode code) => code switch
    {
        StepFreeIssueCode.OpenOutage or StepFreeIssueCode.FacilityNotPresent => MessageSeverity.Warning,
        _ => MessageSeverity.Caution
    };

    private static string IssueText(StationAssessment s, StepFreeIssueCode code, string types, StepFreeIssue first) => code switch
    {
        StepFreeIssueCode.OpenOutage =>
            $"There is an open outage report for the {types} at {s.StationName}. This journey may not be step-free.",
        StepFreeIssueCode.FacilityNotPresent =>
            $"Records say there is no {types} at {s.StationName} (source: {Humanise(first.Source ?? "unknown")}, checked {Date(first.CheckedAtUtc)}).",
        StepFreeIssueCode.ReportedOutage =>
            $"There is an unconfirmed report of a problem with the {types} at {s.StationName}. It has not been checked by the operator.",
        StepFreeIssueCode.StaleEvidence =>
            $"The information about the {types} at {s.StationName} is out of date (last checked {Date(first.CheckedAtUtc)}). Check with the station before you travel.",
        StepFreeIssueCode.UnknownEvidence =>
            $"There is no reliable information about the {types} at {s.StationName}. We cannot say whether it is there or working.",
        StepFreeIssueCode.ConflictingEvidence =>
            $"A newer report disagrees with the verified record for the {types} at {s.StationName}.",
        _ =>
            $"{s.StationName} has no elevator or ramp records, so we cannot say how to reach the platform without steps."
    };

    private static StationAssessment? Find(StepFreeAssessment? sf, string role) =>
        sf?.Stations.FirstOrDefault(s => s.Role == role);

    private static string Date(DateTime? d) =>
        d?.ToString("d MMMM yyyy", CultureInfo.InvariantCulture) ?? "date unknown";

    private static string Humanise(string pascal) =>
        Regex.Replace(pascal, "(?<!^)([A-Z])", " $1").ToLowerInvariant();

    private static string LowerFirst(string s) =>
        s.Length == 0 ? s : char.ToLowerInvariant(s[0]) + s[1..];

    private static string JoinWords(IEnumerable<string?> items)
    {
        var list = items.Where(i => !string.IsNullOrWhiteSpace(i)).Select(i => i!).ToList();
        return list.Count switch
        {
            0 => "",
            1 => list[0],
            2 => $"{list[0]} and {list[1]}",
            _ => string.Join(", ", list.Take(list.Count - 1)) + " and " + list[^1]
        };
    }
}
