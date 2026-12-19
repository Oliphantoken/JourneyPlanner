namespace api.Labels;

/// <summary>
/// Freshness limits, bound from the "Freshness" section of appsettings.json.
/// Facility data is fresh for 90 days and outage reports for 48 hours. Limits are inclusive.
/// </summary>
public class FreshnessOptions
{
    public TimeSpan FacilityData { get; set; } = TimeSpan.FromDays(90);
    public TimeSpan OutageReports { get; set; } = TimeSpan.FromHours(48);
}
