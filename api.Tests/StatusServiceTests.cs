using api.Labels;

namespace api.Tests;

public class StatusServiceTests
{
    private sealed class FakeClock : TimeProvider
    {
        private readonly DateTimeOffset _now;
        public FakeClock(DateTimeOffset now) => _now = now;
        public override DateTimeOffset GetUtcNow() => _now;
    }

    private static readonly DateTime Now = new(2026, 12, 15, 12, 0, 0, DateTimeKind.Utc);

    private static StatusService Service() =>
        new(new FreshnessOptions(), new FakeClock(new DateTimeOffset(Now)));

    private static EvidenceInput Ev(string status, string source, TimeSpan ago, bool? present = null) =>
        new(status, source, Now - ago, present);

    private static OutageInput Out(string origin, TimeSpan ago, TimeSpan? resolvedAgo = null) =>
        new(origin, Now - ago, resolvedAgo is null ? null : Now - resolvedAgo.Value);

    [Fact]
    public void No_evidence_is_unknown()
    {
        var r = Service().EvaluateFacility(Array.Empty<EvidenceInput>());
        Assert.Equal(StatusLabel.Unknown, r.Label);
        Assert.Equal(StatusReason.NoEvidence, r.Reason);
    }

    [Fact]
    public void Only_unknown_status_is_unknown()
    {
        var r = Service().EvaluateFacility(new[] { Ev("Unknown", "OfficialPage", TimeSpan.FromDays(1)) });
        Assert.Equal(StatusLabel.Unknown, r.Label);
        Assert.Equal(StatusReason.OnlyUnknownEvidence, r.Reason);
    }

    [Fact]
    public void Fresh_site_visit_is_verified()
    {
        var r = Service().EvaluateFacility(new[] { Ev("Verified", "SiteVisit", TimeSpan.FromDays(5), true) });
        Assert.Equal(StatusLabel.Verified, r.Label);
        Assert.Equal("SiteVisit", r.Source);
        Assert.True(r.Present);
    }

    [Fact]
    public void Verified_past_ninety_days_is_stale_and_keeps_age()
    {
        var r = Service().EvaluateFacility(new[] { Ev("Verified", "OfficialPage", TimeSpan.FromDays(91), true) });
        Assert.Equal(StatusLabel.Stale, r.Label);
        Assert.Equal(TimeSpan.FromDays(91), r.Age);
        Assert.True(r.Present);
    }

    [Fact]
    public void Exactly_ninety_days_is_still_fresh()
    {
        var r = Service().EvaluateFacility(new[] { Ev("Verified", "OfficialPage", TimeSpan.FromDays(90)) });
        Assert.Equal(StatusLabel.Verified, r.Label);
    }

    [Fact]
    public void One_minute_past_ninety_days_is_stale()
    {
        var ago = TimeSpan.FromDays(90) + TimeSpan.FromMinutes(1);
        var r = Service().EvaluateFacility(new[] { Ev("Verified", "OfficialPage", ago) });
        Assert.Equal(StatusLabel.Stale, r.Label);
    }

    [Fact]
    public void Fresh_community_report_is_reported()
    {
        var r = Service().EvaluateFacility(new[] { Ev("Reported", "CommunityReport", TimeSpan.FromDays(2)) });
        Assert.Equal(StatusLabel.Reported, r.Label);
        Assert.Equal(StatusReason.FreshReported, r.Reason);
    }

    [Fact]
    public void Reported_past_limit_is_stale()
    {
        var r = Service().EvaluateFacility(new[] { Ev("Reported", "CommunityReport", TimeSpan.FromDays(120)) });
        Assert.Equal(StatusLabel.Stale, r.Label);
    }

    [Fact]
    public void Newer_disagreeing_report_shows_reported_with_conflict()
    {
        var r = Service().EvaluateFacility(new[]
        {
            Ev("Verified", "SiteVisit", TimeSpan.FromDays(10), true),
            Ev("Reported", "CommunityReport", TimeSpan.FromDays(1), false)
        });
        Assert.Equal(StatusLabel.Reported, r.Label);
        Assert.True(r.HasConflict);
        Assert.Equal(StatusReason.ReportedDisagreesWithVerified, r.Reason);
    }

    [Fact]
    public void Newer_agreeing_report_keeps_verified()
    {
        var r = Service().EvaluateFacility(new[]
        {
            Ev("Verified", "SiteVisit", TimeSpan.FromDays(10), true),
            Ev("Reported", "CommunityReport", TimeSpan.FromDays(1), true)
        });
        Assert.Equal(StatusLabel.Verified, r.Label);
        Assert.False(r.HasConflict);
    }

    [Fact]
    public void Verified_from_a_disallowed_source_is_downgraded_to_reported()
    {
        var r = Service().EvaluateFacility(new[] { Ev("Verified", "CommunityReport", TimeSpan.FromDays(1)) });
        Assert.Equal(StatusLabel.Reported, r.Label);
    }

    [Fact]
    public void Future_dated_evidence_is_ignored()
    {
        var r = Service().EvaluateFacility(new[] { Ev("Verified", "OfficialPage", TimeSpan.FromDays(-2)) });
        Assert.Equal(StatusLabel.Unknown, r.Label);
    }

    [Fact]
    public void Open_official_outage_is_verified_and_affects_routing()
    {
        var r = Service().EvaluateOutage(Out("OfficialPage", TimeSpan.FromHours(1)));
        Assert.Equal(StatusLabel.Verified, r.Label);
        Assert.True(r.IsOpen);
        Assert.True(r.AffectsRouting);
    }

    [Fact]
    public void Open_community_outage_is_reported_and_affects_routing()
    {
        var r = Service().EvaluateOutage(Out("CommunityReport", TimeSpan.FromHours(5)));
        Assert.Equal(StatusLabel.Reported, r.Label);
        Assert.True(r.AffectsRouting);
    }

    [Fact]
    public void Outage_at_exactly_forty_eight_hours_is_not_stale()
    {
        var r = Service().EvaluateOutage(Out("CommunityReport", TimeSpan.FromHours(48)));
        Assert.Equal(StatusLabel.Reported, r.Label);
    }

    [Fact]
    public void Outage_past_forty_eight_hours_is_stale_and_does_not_affect_routing()
    {
        var r = Service().EvaluateOutage(Out("CommunityReport", TimeSpan.FromHours(48) + TimeSpan.FromMinutes(1)));
        Assert.Equal(StatusLabel.Stale, r.Label);
        Assert.True(r.IsOpen);
        Assert.False(r.AffectsRouting);
    }

    [Fact]
    public void Resolved_outage_is_not_open_and_has_no_label()
    {
        var r = Service().EvaluateOutage(Out("OfficialPage", TimeSpan.FromHours(10), TimeSpan.FromHours(2)));
        Assert.Null(r.Label);
        Assert.False(r.IsOpen);
        Assert.False(r.AffectsRouting);
    }

    [Fact]
    public void Future_dated_outage_is_ignored()
    {
        var r = Service().EvaluateOutage(Out("CommunityReport", TimeSpan.FromHours(-3)));
        Assert.Null(r.Label);
        Assert.Equal(StatusReason.FutureDated, r.Reason);
    }

    [Fact]
    public void Labels_never_include_a_bare_accessible()
    {
        Assert.DoesNotContain("Accessible", Enum.GetNames<StatusLabel>());
    }
}
