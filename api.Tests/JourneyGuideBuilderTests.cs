using api.DTOs;
using api.Journeys;
using Xunit;

namespace api.Tests;

public class JourneyGuideBuilderTests
{
    private static readonly DateTime Dec1 = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

    private static StatusDTO St(string label, bool conflict = false) =>
        label == "Unknown"
            ? new StatusDTO("Unknown", "OnlyUnknownEvidence", null, null, null, null, false)
            : new StatusDTO(label, "Test", "DeskAudit", Dec1, 100, true, conflict);

    private static FacilityDTO F(string type, StatusDTO s, string? loc = null, params OutageDTO[] outages) =>
        new(1, type, null, loc, null, null, null, s, outages.ToList());

    private static StationDetail Fine(string code, string name, List<StationNoteDTO>? notes = null) =>
        new(code, name, new(), new(),
            new List<FacilityDTO>
            {
                F("Lift", St("Reported"), "Ground to ticket hall; elevated platform"),
                F("Ramp", St("Reported"), "Set far from CMS bridge descent")
            },
            notes ?? new());

    private static StationDetail Unknown(string code, string name) =>
        new(code, name, new(), new(),
            new List<FacilityDTO> { F("Lift", St("Unknown")), F("Ramp", St("Unknown")) }, new());

    private static StationDetail With(string code, string name, params FacilityDTO[] f) =>
        new(code, name, new(), new(), f.ToList(), new());

    private static JourneyPlan Plan(string from, string to, bool minutes = false)
    {
        int? m(int v) => minutes ? v : null;
        var stops = new List<LineStop>
        {
            new("MAR", "Marina", 1, m(4)), new("NAT", "National Theatre", 2, m(3)),
            new("IGA", "Iganmu", 3, m(5)), new("ALA", "Alaba", 4, m(6)), new("MIL", "Mile 2", 5, null)
        };
        return JourneyPlanner.Plan("Blue Line", "#000000", stops, from, to);
    }

    private static JourneyGuideDTO Guide(string from, string to, StationDetail a, StationDetail b, bool minutes = false)
    {
        var plan = Plan(from, to, minutes);
        return JourneyGuideBuilder.Build(plan, StepFreeAssessor.Assess(a, b));
    }

    private static JourneyGuideDTO MarToMil() =>
        Guide("MAR", "MIL", Fine("MAR", "Marina"), Fine("MIL", "Mile 2"));

    [Fact]
    public void Documented_headline_names_both_stations_and_says_status_is_not_confirmed()
    {
        var g = MarToMil();

        Assert.Contains("Marina", g.Headline);
        Assert.Contains("Mile 2", g.Headline);
        Assert.Contains("not confirmed", g.Headline);
    }

    [Fact]
    public void Steps_are_enter_ride_exit_with_direction_and_stop_count()
    {
        var g = MarToMil();

        Assert.Equal(new[] { LegKind.EnterStation, LegKind.Ride, LegKind.ExitStation }, g.Steps.Select(s => s.Kind));
        Assert.Contains("Take the Blue Line towards Mile 2 for 4 stops to Mile 2", g.Steps[1].Text);
        Assert.DoesNotContain("minutes", g.Steps[1].Text);
    }

    [Fact]
    public void Minutes_are_shown_only_when_known()
    {
        var g = Guide("MAR", "ALA", Fine("MAR", "Marina"), Fine("ALA", "Alaba"), minutes: true);

        Assert.Contains("3 stops", g.Steps[1].Text);
        Assert.Contains("(12 minutes)", g.Steps[1].Text);
    }

    [Fact]
    public void Steps_have_titles_and_the_ride_says_no_change_of_trains()
    {
        var g = MarToMil();

        Assert.Equal(new[] { "Start at Marina", "Ride the Blue Line", "Exit at Mile 2" }, g.Steps.Select(s => s.Title));
        Assert.Contains("You do not need to change trains.", g.Steps[1].Text);
        Assert.Contains("Then go to the platform for trains towards Mile 2.", g.Steps[0].Text);
    }

    [Fact]
    public void Route_only_steps_still_have_titles_and_no_access_claims()
    {
        var g = JourneyGuideBuilder.Build(Plan("MAR", "MIL"), null);

        Assert.Equal("Start at Marina", g.Steps[0].Title);
        Assert.DoesNotContain("elevator", g.Steps[0].Text);
        Assert.Equal("Then leave the station.", g.Steps[2].Text);
    }

    [Fact]
    public void Guide_says_elevator_never_lift()
    {
        var stale = With("MAR", "Marina", F("Lift", St("Stale")), F("Ramp", St("Reported")));

        var g = Guide("MAR", "MIL", stale, Fine("MIL", "Mile 2"));

        var all = string.Join(" ", g.Steps.Select(s => s.Text).Concat(g.Messages.Select(m => m.Text))).ToLowerInvariant();
        Assert.Contains("elevator", all);
        Assert.DoesNotContain("lift", all);
    }

    [Fact]
    public void Community_report_gives_an_unconfirmed_caution_and_keeps_the_route()
    {
        var outage = new OutageDTO(1, "Reported", "Test", "OutOfService", Dec1, 5, false, true);
        var reported = With("MAR", "Marina", F("Lift", St("Reported"), null, outage));

        var g = Guide("MAR", "MIL", reported, Fine("MIL", "Mile 2"));

        var m = Assert.Single(g.Messages, x => x.Kind == "ReportedOutage");
        Assert.Equal(MessageSeverity.Caution, m.Severity);
        Assert.Contains("unconfirmed report", m.Text);
        Assert.Contains("listed in station records", g.Headline);
    }

    [Fact]
    public void Step_free_entrance_is_worded_plainly()
    {
        var stale = With("MAR", "Marina", F("StepFreeEntrance", St("Stale")));

        var g = Guide("MAR", "MIL", stale, Fine("MIL", "Mile 2"));

        var m = Assert.Single(g.Messages, x => x.Kind == "StaleEvidence");
        Assert.Contains("step-free entrance at Marina", m.Text);
    }

    [Fact]
    public void One_stop_is_singular()
    {
        var g = Guide("NAT", "IGA", Fine("NAT", "National Theatre"), Fine("IGA", "Iganmu"));

        Assert.Contains("for 1 stop to", g.Steps[1].Text);
    }

    [Fact]
    public void Documented_steps_list_facilities_with_their_locations()
    {
        var g = MarToMil();

        Assert.Contains("elevator (ground to ticket hall; elevated platform)", g.Steps[0].Text);
        Assert.Contains("ramp (set far from CMS bridge descent)", g.Steps[0].Text);
    }

    [Fact]
    public void Unknown_station_gets_one_grouped_message_and_no_facility_list()
    {
        var g = Guide("MAR", "ALA", Fine("MAR", "Marina"), Unknown("ALA", "Alaba"));

        Assert.Contains("not enough information", g.Headline);
        var unknown = Assert.Single(g.Messages, m => m.Kind == "UnknownEvidence");
        Assert.Contains("elevator and ramp at Alaba", unknown.Text);
        Assert.Contains("no reliable information", g.Steps[2].Text);
        Assert.DoesNotContain("Listed step-free", g.Steps[2].Text);
    }

    [Fact]
    public void Open_outage_gives_no_suitable_route_and_a_warning_first()
    {
        var outage = new OutageDTO(1, "Verified", "Test", "OutOfService", Dec1, 5, false, true);
        var blocked = With("MAR", "Marina", F("Lift", St("Reported"), null, outage));

        var g = Guide("MAR", "MIL", blocked, Fine("MIL", "Mile 2"));

        Assert.StartsWith("No suitable step-free route", g.Headline);
        Assert.Equal(MessageSeverity.Warning, g.Messages[0].Severity);
        Assert.Equal("OpenOutage", g.Messages[0].Kind);
    }

    [Fact]
    public void Stale_message_gives_the_last_checked_date()
    {
        var stale = With("MAR", "Marina", F("Lift", St("Stale")), F("Ramp", St("Reported")));

        var g = Guide("MAR", "MIL", stale, Fine("MIL", "Mile 2"));

        var m = Assert.Single(g.Messages, x => x.Kind == "StaleEvidence");
        Assert.Equal(MessageSeverity.Caution, m.Severity);
        Assert.Contains("1 December 2026", m.Text);
    }

    [Fact]
    public void Each_station_has_a_source_line_with_source_and_date()
    {
        var g = MarToMil();

        var source = g.Messages.Where(m => m.Kind == "Source").ToList();
        Assert.Equal(2, source.Count);
        Assert.Contains("Source: desk audit, checked 1 December 2026", source[0].Text);
    }

    [Fact]
    public void Notes_carry_their_trust_label_and_detours_are_cautions()
    {
        var notes = new List<StationNoteDTO> { new(1, "DetourWarning", "Use the far side ramp.", St("Reported")) };

        var g = Guide("MAR", "MIL", Fine("MAR", "Marina"), Fine("MIL", "Mile 2", notes));

        var m = Assert.Single(g.Messages, x => x.Kind == "Note");
        Assert.Equal(MessageSeverity.Caution, m.Severity);
        Assert.Contains("Use the far side ramp.", m.Text);
        Assert.Contains("(Reported; desk audit, 1 December 2026)", m.Text);
    }

    [Fact]
    public void Without_step_free_information_the_guide_is_route_only()
    {
        var g = JourneyGuideBuilder.Build(Plan("MAR", "MIL"), null);

        Assert.Null(g.Outcome);
        Assert.Null(g.Label);
        Assert.Empty(g.Messages);
        Assert.Equal(3, g.Steps.Count);
        Assert.StartsWith("Route only", g.Headline);
    }

    [Fact]
    public void Messages_are_ordered_most_serious_first()
    {
        var outage = new OutageDTO(1, "Verified", "Test", "OutOfService", Dec1, 5, false, true);
        var blocked = With("MAR", "Marina", F("Lift", St("Reported"), null, outage));

        var g = Guide("MAR", "ALA", blocked, Unknown("ALA", "Alaba"));

        var severities = g.Messages.Select(m => (int)m.Severity).ToList();
        Assert.Equal(severities.OrderByDescending(x => x), severities);
    }

    [Fact]
    public void Conflict_message_is_a_caution()
    {
        var conflict = With("MAR", "Marina", F("Lift", St("Verified", conflict: true)));

        var g = Guide("MAR", "MIL", conflict, Fine("MIL", "Mile 2"));

        var m = Assert.Single(g.Messages, x => x.Kind == "ConflictingEvidence");
        Assert.Equal(MessageSeverity.Caution, m.Severity);
    }

    [Fact]
    public void No_guide_text_ever_says_accessible_or_working_now()
    {
        var outage = new OutageDTO(1, "Verified", "Test", "OutOfService", Dec1, 5, false, true);
        var guides = new[]
        {
            MarToMil(),
            Guide("MAR", "ALA", Fine("MAR", "Marina"), Unknown("ALA", "Alaba")),
            Guide("MAR", "MIL", With("MAR", "Marina", F("Lift", St("Stale"))), Fine("MIL", "Mile 2")),
            Guide("MAR", "MIL", With("MAR", "Marina", F("Lift", St("Reported"), null, outage)), Fine("MIL", "Mile 2")),
            Guide("MAR", "MIL", With("MAR", "Marina", F("Escalator", St("Reported"))), Fine("MIL", "Mile 2")),
            JourneyGuideBuilder.Build(Plan("MAR", "MIL"), null)
        };

        foreach (var g in guides)
        {
            var all = string.Join(" ", new[] { g.Headline, g.Disclaimer }
                .Concat(g.Steps.Select(s => s.Text)).Concat(g.Messages.Select(m => m.Text))).ToLowerInvariant();

            Assert.DoesNotContain("accessible", all);
            Assert.DoesNotContain("working now", all);
        }
    }
}
