using api.DTOs;
using api.Entities;
using api.Labels;
using api.Utils;

namespace api.Tests;

public class MapperTests
{
    [Fact]
    public void ToDTO_rounds_age_down_to_whole_hours()
    {
        var result = new StatusResult(
            StatusLabel.Stale, StatusReason.AllEvidenceOlderThanLimit, "SiteVisit",
            new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc), TimeSpan.FromHours(25.9), true, false);

        var dto = StatusDTOMapper.ToDTO(result);

        Assert.Equal("Stale", dto.Label);
        Assert.Equal("AllEvidenceOlderThanLimit", dto.Reason);
        Assert.Equal(25, dto.AgeHours);
        Assert.True(dto.Present);
    }

    [Fact]
    public void ToDTO_for_unknown_has_no_source_date_or_age()
    {
        var dto = StatusDTOMapper.ToDTO(StatusResult.Unknown(StatusReason.NoEvidence));

        Assert.Equal("Unknown", dto.Label);
        Assert.Equal("NoEvidence", dto.Reason);
        Assert.Null(dto.Source);
        Assert.Null(dto.CheckedAtUtc);
        Assert.Null(dto.AgeHours);
        Assert.False(dto.HasConflict);
    }

    [Fact]
    public void ToOutageInput_maps_origin_as_text_and_keeps_utc()
    {
        var report = new OutageReport
        {
            Origin = SourceType.CommunityReport,
            ReportedAtUtc = new DateTime(2026, 12, 15, 8, 0, 0, DateTimeKind.Unspecified),
            ResolvedAtUtc = null
        };

        var input = EvidenceMapper.ToOutageInput(report);

        Assert.Equal("CommunityReport", input.Origin);
        Assert.Equal(DateTimeKind.Utc, input.ReportedAtUtc.Kind);
        Assert.Equal(report.ReportedAtUtc.Ticks, input.ReportedAtUtc.Ticks);
        Assert.Null(input.ResolvedAtUtc);
    }

    [Fact]
    public void AsUtc_marks_unspecified_dates_as_utc_without_shifting_them()
    {
        var unspecified = new DateTime(2026, 12, 15, 8, 0, 0, DateTimeKind.Unspecified);

        var result = EvidenceMapper.AsUtc(unspecified);

        Assert.Equal(DateTimeKind.Utc, result.Kind);
        Assert.Equal(unspecified.Ticks, result.Ticks);
    }

    [Fact]
    public void ToOutageDTO_copies_open_outage_fields_and_never_a_note()
    {
        var report = new OutageReport
        {
            Id = 7,
            Issue = OutageIssue.OutOfService,
            ReportedAtUtc = new DateTime(2026, 12, 15, 8, 0, 0, DateTimeKind.Utc),
            IsSample = true,
            Note = "private note"
        };
        var status = new OutageStatus(
            StatusLabel.Reported, true, true, StatusReason.OutageCommunityOpen, TimeSpan.FromHours(5.5));

        var dto = StatusDTOMapper.ToOutageDTO(report, status);

        Assert.Equal(7, dto.Id);
        Assert.Equal("Reported", dto.Label);
        Assert.Equal("OutOfService", dto.Issue);
        Assert.Equal(5, dto.AgeHours);
        Assert.True(dto.IsSample);
        Assert.True(dto.AffectsRouting);
        Assert.DoesNotContain(
            typeof(OutageDTO).GetProperties(), p => p.Name.Equals("Note", StringComparison.OrdinalIgnoreCase));
    }
}
