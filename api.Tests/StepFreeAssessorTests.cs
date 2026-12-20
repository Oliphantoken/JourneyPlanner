using api.DTOs;
using api.Journeys;
using Xunit;

namespace api.Tests;

public class StepFreeAssessorTests
{
    private static readonly DateTime Dec1 = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Nov1 = new(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc);

    private static StatusDTO Status(string label, bool? present = true, bool conflict = false, DateTime? checkedAt = null) =>
        label == "Unknown"
            ? new StatusDTO("Unknown", "OnlyUnknownEvidence", null, null, null, null, false)
            : new StatusDTO(label, "Test", "DeskAudit", checkedAt ?? Dec1, 100, present, conflict);

    private static FacilityDTO Facility(string type, StatusDTO status, params OutageDTO[] outages) =>
        new(1, type, null, "somewhere", null, null, null, status, outages.ToList());

    private static OutageDTO Outage(bool affectsRouting, string label = "Verified") =>
        new(1, label, "Test", "OutOfService", Dec1, 5, false, affectsRouting);

    private static StationDetail Station(string code, params FacilityDTO[] facilities) =>
        new(code, code, new(), new(), facilities.ToList(), new());

    private static StationDetail Fine(string code) =>
        Station(code, Facility("Lift", Status("Reported")), Facility("Ramp", Status("Reported")));

    private static StationDetail Alaba() =>
        Station("ALA", Facility("Lift", Status("Unknown")), Facility("Ramp", Status("Unknown")));

    [Fact]
    public void Reported_lift_and_ramp_are_documented_not_verified()
    {
        var a = StepFreeAssessor.Assess(Fine("MAR"), Fine("MIL"));

        Assert.Equal(StepFreeOutcome.Documented, a.Outcome);
        Assert.Equal("Reported", a.Label);
    }

    [Fact]
    public void Weakest_label_among_lift_and_ramp_wins()
    {
        var s = Station("MAR", Facility("Lift", Status("Verified")), Facility("Ramp", Status("Reported")));

        var a = StepFreeAssessor.Assess(s, Fine("MIL"));

        Assert.Equal("Reported", a.Stations[0].Label);
        Assert.Equal(StepFreeOutcome.Documented, a.Outcome);
    }

    [Fact]
    public void Stale_facility_needs_a_check()
    {
        var s = Station("MAR", Facility("Lift", Status("Stale")), Facility("Ramp", Status("Reported")));

        var a = StepFreeAssessor.Assess(s, Fine("MIL"));

        Assert.Equal(StepFreeOutcome.NeedsCheck, a.Outcome);
        Assert.Equal("Stale", a.Label);
        Assert.Contains(a.Stations[0].Issues, i => i.Code == StepFreeIssueCode.StaleEvidence);
    }

    [Fact]
    public void Unknown_evidence_gives_unknown_not_a_guess()
    {
        var a = StepFreeAssessor.Assess(Fine("MAR"), Alaba());

        Assert.Equal(StepFreeOutcome.Unknown, a.Outcome);
        Assert.Equal("Unknown", a.Label);
        Assert.Contains(a.Stations[1].Issues, i => i.Code == StepFreeIssueCode.UnknownEvidence);
    }

    [Fact]
    public void Station_with_only_other_facility_types_is_unknown()
    {
        var s = Station("MAR", Facility("Escalator", Status("Reported")));

        var a = StepFreeAssessor.Assess(s, Fine("MIL"));

        Assert.Equal(StepFreeOutcome.Unknown, a.Stations[0].Outcome);
        Assert.Contains(a.Stations[0].Issues, i => i.Code == StepFreeIssueCode.NoStepFreeFacilityData);
    }

    [Fact]
    public void Step_free_entrance_counts_as_a_step_free_facility()
    {
        var s = Station("MAR", Facility("StepFreeEntrance", Status("Reported")));

        var a = StepFreeAssessor.Assess(s, Fine("MIL"));

        Assert.Equal(StepFreeOutcome.Documented, a.Stations[0].Outcome);
    }

    [Fact]
    public void Station_with_no_facilities_is_unknown()
    {
        var a = StepFreeAssessor.Assess(Station("MAR"), Fine("MIL"));

        Assert.Equal(StepFreeOutcome.Unknown, a.Outcome);
        Assert.Null(a.Stations[0].Source);
    }

    [Fact]
    public void Fresh_evidence_that_a_facility_is_not_present_blocks_the_route()
    {
        var s = Station("MAR", Facility("Lift", Status("Reported", present: false)), Facility("Ramp", Status("Reported")));

        var a = StepFreeAssessor.Assess(s, Fine("MIL"));

        Assert.Equal(StepFreeOutcome.NoSuitableRoute, a.Outcome);
        Assert.Contains(a.Stations[0].Issues, i => i.Code == StepFreeIssueCode.FacilityNotPresent);
    }

    [Fact]
    public void Stale_evidence_that_a_facility_is_not_present_does_not_block()
    {
        var s = Station("MAR", Facility("Lift", Status("Stale", present: false)), Facility("Ramp", Status("Reported")));

        var a = StepFreeAssessor.Assess(s, Fine("MIL"));

        Assert.Equal(StepFreeOutcome.NeedsCheck, a.Outcome);
    }

    [Fact]
    public void Open_outage_that_affects_routing_blocks_the_route()
    {
        var s = Station("MAR", Facility("Lift", Status("Reported"), Outage(true)), Facility("Ramp", Status("Reported")));

        var a = StepFreeAssessor.Assess(s, Fine("MIL"));

        Assert.Equal(StepFreeOutcome.NoSuitableRoute, a.Outcome);
        Assert.Contains(a.Stations[0].Issues, i => i.Code == StepFreeIssueCode.OpenOutage);
    }

    [Fact]
    public void Community_reported_outage_is_a_caution_and_never_blocks()
    {
        var s = Station("MAR", Facility("Lift", Status("Reported"), Outage(true, "Reported")), Facility("Ramp", Status("Reported")));

        var a = StepFreeAssessor.Assess(s, Fine("MIL"));

        Assert.Equal(StepFreeOutcome.Documented, a.Outcome);
        Assert.Contains(a.Stations[0].Issues, i => i.Code == StepFreeIssueCode.ReportedOutage);
        Assert.DoesNotContain(a.Stations[0].Issues, i => i.Code == StepFreeIssueCode.OpenOutage);
    }

    [Fact]
    public void Verified_outage_blocks_even_when_a_community_report_also_exists()
    {
        var s = Station("MAR", Facility("Lift", Status("Reported"), Outage(true, "Reported"), Outage(true, "Verified")));

        var a = StepFreeAssessor.Assess(s, Fine("MIL"));

        Assert.Equal(StepFreeOutcome.NoSuitableRoute, a.Outcome);
    }

    [Fact]
    public void Outage_that_does_not_affect_routing_is_ignored()
    {
        var s = Station("MAR", Facility("Lift", Status("Reported"), Outage(false)), Facility("Ramp", Status("Reported")));

        var a = StepFreeAssessor.Assess(s, Fine("MIL"));

        Assert.Equal(StepFreeOutcome.Documented, a.Outcome);
        Assert.Empty(a.Stations[0].Issues);
    }

    [Fact]
    public void No_suitable_route_outranks_unknown()
    {
        var blocked = Station("MAR", Facility("Lift", Status("Reported"), Outage(true)));

        var a = StepFreeAssessor.Assess(blocked, Alaba());

        Assert.Equal(StepFreeOutcome.NoSuitableRoute, a.Outcome);
    }

    [Fact]
    public void Journey_label_is_the_weakest_of_the_two_stations()
    {
        var a = StepFreeAssessor.Assess(Fine("MAR"), Alaba());

        Assert.Equal(StepFreeOutcome.Documented, a.Stations[0].Outcome);
        Assert.Equal(StepFreeOutcome.Unknown, a.Stations[1].Outcome);
        Assert.Equal("Unknown", a.Label);
    }

    [Fact]
    public void Conflict_is_flagged_without_changing_the_label()
    {
        var s = Station("MAR", Facility("Lift", Status("Verified", conflict: true)), Facility("Ramp", Status("Verified")));

        var a = StepFreeAssessor.Assess(s, Fine("MIL"));

        Assert.Equal("Verified", a.Stations[0].Label);
        Assert.Contains(a.Stations[0].Issues, i => i.Code == StepFreeIssueCode.ConflictingEvidence);
    }

    [Fact]
    public void Unknown_escalator_does_not_affect_the_result()
    {
        var s = Station("MAR", Facility("Lift", Status("Reported")), Facility("Escalator", Status("Unknown")));

        var a = StepFreeAssessor.Assess(s, Fine("MIL"));

        Assert.Equal(StepFreeOutcome.Documented, a.Outcome);
    }

    [Fact]
    public void Station_notes_are_passed_through()
    {
        var notes = new List<StationNoteDTO> { new(1, "DetourWarning", "text", Status("Reported")) };
        var s = new StationDetail("MIL", "Mile 2", new(), new(), Fine("MIL").Facilities, notes);

        var a = StepFreeAssessor.Assess(Fine("MAR"), s);

        Assert.Single(a.Stations[1].Notes);
        Assert.Equal("DetourWarning", a.Stations[1].Notes[0].Kind);
    }

    [Fact]
    public void Station_source_and_date_come_from_the_oldest_of_the_weakest_evidence()
    {
        var s = Station("MAR",
            Facility("Lift", Status("Reported", checkedAt: Dec1)),
            Facility("Ramp", Status("Reported", checkedAt: Nov1)));

        var a = StepFreeAssessor.Assess(s, Fine("MIL"));

        Assert.Equal(Nov1, a.Stations[0].CheckedAtUtc);
        Assert.Equal("DeskAudit", a.Stations[0].Source);
    }
}
