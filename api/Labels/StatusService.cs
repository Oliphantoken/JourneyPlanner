namespace api.Labels;

/// <summary>
/// Pure rules that turn stored evidence into a status label.
/// Has no database access. Time comes from an injected clock, so every rule can be tested.
/// Stale is computed here and never stored.
/// </summary>
public sealed class StatusService
{
    private static readonly HashSet<string> VerifiableSources =
        new(StringComparer.OrdinalIgnoreCase) { "OfficialPage", "SiteVisit" };

    private readonly FreshnessOptions _options;
    private readonly TimeProvider _clock;

    public StatusService(FreshnessOptions options, TimeProvider clock)
    {
        _options = options;
        _clock = clock;
    }

    public StatusResult EvaluateFacility(IEnumerable<EvidenceInput> evidence)
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        var all = evidence.ToList();

        if (all.Count == 0)
            return StatusResult.Unknown(StatusReason.NoEvidence);

        var notFuture = all.Where(e => e.CheckedAtUtc <= now).ToList();
        if (notFuture.Count == 0)
            return StatusResult.Unknown(StatusReason.NoEvidence);

        var usable = new List<(EvidenceInput Item, StatusLabel Kind)>();
        foreach (var e in notFuture)
        {
            var kind = Classify(e);
            if (kind is not null)
                usable.Add((e, kind.Value));
        }

        if (usable.Count == 0)
            return StatusResult.Unknown(StatusReason.OnlyUnknownEvidence);

        var limit = _options.FacilityData;
        var fresh = usable.Where(x => now - x.Item.CheckedAtUtc <= limit).ToList();

        if (fresh.Count == 0)
        {
            var newest = usable.OrderByDescending(x => x.Item.CheckedAtUtc).First().Item;
            return Build(StatusLabel.Stale, StatusReason.AllEvidenceOlderThanLimit, newest, now, false);
        }

        var verified = fresh
            .Where(x => x.Kind == StatusLabel.Verified)
            .OrderByDescending(x => x.Item.CheckedAtUtc)
            .Select(x => x.Item)
            .FirstOrDefault();

        var reported = fresh
            .Where(x => x.Kind == StatusLabel.Reported)
            .OrderByDescending(x => x.Item.CheckedAtUtc)
            .Select(x => x.Item)
            .FirstOrDefault();

        if (verified is not null)
        {
            var conflict = reported is not null
                && reported.CheckedAtUtc > verified.CheckedAtUtc
                && reported.Present.HasValue
                && verified.Present.HasValue
                && reported.Present != verified.Present;

            return conflict
                ? Build(StatusLabel.Reported, StatusReason.ReportedDisagreesWithVerified, reported!, now, true)
                : Build(StatusLabel.Verified, StatusReason.FreshVerified, verified, now, false);
        }

        return Build(StatusLabel.Reported, StatusReason.FreshReported, reported!, now, false);
    }

    public OutageStatus EvaluateOutage(OutageInput outage)
    {
        var now = _clock.GetUtcNow().UtcDateTime;

        if (outage.ReportedAtUtc > now)
            return new OutageStatus(null, false, false, StatusReason.FutureDated, null);

        var age = now - outage.ReportedAtUtc;

        if (outage.ResolvedAtUtc is { } resolved && resolved <= now)
            return new OutageStatus(null, false, false, StatusReason.OutageResolved, age);

        if (age > _options.OutageReports)
            return new OutageStatus(StatusLabel.Stale, true, false, StatusReason.OutageOpenPastLimit, age);

        // Anything that is not an allowed official origin is treated as a community report.
        return VerifiableSources.Contains(outage.Origin)
            ? new OutageStatus(StatusLabel.Verified, true, true, StatusReason.OutageOfficialOpen, age)
            : new OutageStatus(StatusLabel.Reported, true, true, StatusReason.OutageCommunityOpen, age);
    }

    // Unknown (or unrecognised) status returns null, so it never counts as evidence.
    // "Verified" from a source that cannot verify is downgraded to Reported (defence in depth).
    private static StatusLabel? Classify(EvidenceInput e)
    {
        if (e.Status.Equals("Verified", StringComparison.OrdinalIgnoreCase))
            return VerifiableSources.Contains(e.Source) ? StatusLabel.Verified : StatusLabel.Reported;

        if (e.Status.Equals("Reported", StringComparison.OrdinalIgnoreCase))
            return StatusLabel.Reported;

        return null;
    }

    private static StatusResult Build(
        StatusLabel label, StatusReason reason, EvidenceInput e, DateTime now, bool conflict) =>
        new(label, reason, e.Source, e.CheckedAtUtc, now - e.CheckedAtUtc, e.Present, conflict);
}
