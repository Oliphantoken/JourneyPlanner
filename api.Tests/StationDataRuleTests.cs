using api.Entities;
using api.Utils;
using api.Labels;
using Xunit;

namespace api.Tests;

public class StationDataRulesTests
{
    private sealed class FakeClock : TimeProvider
    {
        private readonly DateTimeOffset _now;
        public FakeClock(DateTimeOffset now) => _now = now;
        public override DateTimeOffset GetUtcNow() => _now;
    }

    private static readonly DateTime SeedDate = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

    private static StatusService At(DateTime now) =>
        new(new FreshnessOptions(), new FakeClock(new DateTimeOffset(now, TimeSpan.Zero)));

    private static readonly DateTime Today = new(2026, 12, 19, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Desk_audit_reported_record_shows_as_reported()
    {
        var r = At(Today).EvaluateFacility(new[] { new EvidenceInput("Reported", "DeskAudit", SeedDate, true) });

        Assert.Equal(StatusLabel.Reported, r.Label);
        Assert.Equal(StatusReason.FreshReported, r.Reason);
        Assert.Equal("DeskAudit", r.Source);
    }

    [Fact]
    public void Desk_audit_can_never_be_verified()
    {
        var r = At(Today).EvaluateFacility(new[] { new EvidenceInput("Verified", "DeskAudit", SeedDate, true) });

        Assert.Equal(StatusLabel.Reported, r.Label);
    }

    [Fact]
    public void Alaba_style_unknown_record_shows_as_unknown()
    {
        var r = At(Today).EvaluateFacility(new[] { new EvidenceInput("Unknown", "DeskAudit", SeedDate) });

        Assert.Equal(StatusLabel.Unknown, r.Label);
        Assert.Equal(StatusReason.OnlyUnknownEvidence, r.Reason);
    }

    [Fact]
    public void Seed_date_stays_fresh_until_exactly_ninety_days_then_goes_stale()
    {
        var limit = new DateTime(2027, 3, 1, 0, 0, 0, DateTimeKind.Utc);
        var evidence = new[] { new EvidenceInput("Reported", "DeskAudit", SeedDate, true) };

        Assert.Equal(StatusLabel.Reported, At(limit).EvaluateFacility(evidence).Label);
        Assert.Equal(StatusLabel.Stale, At(limit.AddMinutes(1)).EvaluateFacility(evidence).Label);
    }

    [Fact]
    public void Station_note_maps_to_evidence_without_a_present_value()
    {
        var note = new StationNote
        {
            Source = SourceType.DeskAudit,
            Status = BaseStatus.Reported,
            CheckedAtUtc = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Unspecified)
        };

        var evidence = EvidenceMapper.ToEvidence(note);

        Assert.Equal("Reported", evidence.Status);
        Assert.Equal("DeskAudit", evidence.Source);
        Assert.Equal(DateTimeKind.Utc, evidence.CheckedAtUtc.Kind);
        Assert.Null(evidence.Present);
    }
}
