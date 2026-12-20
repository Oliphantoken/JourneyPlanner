using api.DTOs;
using api.Outages;
using Xunit;

namespace api.Tests;

public class OutageReportValidatorTests
{
    private static ReportOutageRequestDTO Req(int id = 1, string? issue = "OutOfService", string? note = null) =>
        new(id, issue, note);

    [Theory]
    [InlineData("OutOfService")]
    [InlineData("partlyworking")]
    [InlineData("Other")]
    public void Valid_issue_names_are_accepted(string issue)
    {
        Assert.Empty(OutageReportValidator.Validate(Req(issue: issue)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Broken")]
    [InlineData("1")]
    public void Invalid_issue_names_are_rejected(string? issue)
    {
        var errors = OutageReportValidator.Validate(Req(issue: issue));

        Assert.True(errors.ContainsKey("issue"));
    }

    [Fact]
    public void Facility_id_must_be_positive()
    {
        Assert.True(OutageReportValidator.Validate(Req(id: 0)).ContainsKey("facilityId"));
        Assert.True(OutageReportValidator.Validate(Req(id: -3)).ContainsKey("facilityId"));
    }

    [Fact]
    public void Note_of_300_characters_is_accepted_and_301_is_rejected()
    {
        Assert.Empty(OutageReportValidator.Validate(Req(note: new string('a', 300))));
        Assert.True(OutageReportValidator.Validate(Req(note: new string('a', 301))).ContainsKey("note"));
    }

    [Theory]
    [InlineData("Call me on 0803 123 4567")]
    [InlineData("text +234 803 123 4567")]
    [InlineData("me@example.com")]
    public void Notes_with_contact_details_are_rejected(string note)
    {
        Assert.True(OutageReportValidator.Validate(Req(note: note)).ContainsKey("note"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Door stuck on level 2 for 10 days")]
    [InlineData("Broken since 2026-12-19")]
    public void Ordinary_notes_are_accepted(string? note)
    {
        Assert.Empty(OutageReportValidator.Validate(Req(note: note)));
    }

    [Fact]
    public void Several_problems_are_reported_together()
    {
        var errors = OutageReportValidator.Validate(Req(id: 0, issue: "Broken", note: "me@example.com"));

        Assert.Equal(3, errors.Count);
    }
}
