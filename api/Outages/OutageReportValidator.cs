using System.Text.RegularExpressions;
using api.DTOs;
using api.Entities;
using api.Utils;

namespace api.Outages;

/// <summary>
/// Checks an outage report request before anything is stored. Pure logic, so it is easy to test.
/// The reports are anonymous, so the note must not carry personal details:
/// anything that looks like an email address or a phone number is rejected.
/// </summary>
public static partial class OutageReportValidator
{
    /// <summary>The longest note allowed, in characters.</summary>
    public const int MaxNoteLength = 300;

    // A run of digits with common phone separators. Rejected when it holds 9 or more digits,
    // so dates such as 2026-12-19 and small numbers such as "level 2" are fine.
    [GeneratedRegex(@"\+?\d[\d\s\-().]{6,}\d")]
    private static partial Regex NumberLike();

    /// <summary>
    /// Reads the issue name. Not case-sensitive. Numbers are rejected so "1" cannot stand in for a name.
    /// </summary>
    /// <param name="value">The text sent by the traveller.</param>
    /// <param name="issue">The parsed issue when the method returns true.</param>
    public static bool TryParseIssue(string? value, out OutageIssue issue)
    {
        issue = default;
        if (string.IsNullOrWhiteSpace(value)) return false;

        var text = value.Trim();
        if (int.TryParse(text, out _)) return false;

        return Enum.TryParse(text, true, out issue) && Enum.IsDefined(issue);
    }

    /// <summary>
    /// Returns plain-language problems keyed by field name: facilityId, issue or note. Empty means the request is valid.
    /// </summary>
    /// <param name="request">The request to check.</param>
    public static Dictionary<string, string[]> Validate(ReportOutageRequestDTO request)
    {
        var errors = new Dictionary<string, string[]>();

        if (request.FacilityId <= 0)
            errors["facilityId"] = new[] { "Choose a station and a facility to report." };

        if (!TryParseIssue(request.Issue, out _))
            errors["issue"] = new[] { "Choose what is wrong: out of service, partly working, or other." };

        var note = request.Note?.Trim();
        if (!string.IsNullOrEmpty(note))
        {
            if (note.Length > MaxNoteLength)
            {
                errors["note"] = new[] { $"Keep the description to {MaxNoteLength} characters or fewer." };
            }
            else if (note.Contains('@') || NumberLike().Matches(note).Any(m => m.Value.Count(char.IsDigit) >= 9))
            {
                errors["note"] = new[] { "Please do not include names, phone numbers or email addresses." };
            }
        }

        return errors;
    }
}
