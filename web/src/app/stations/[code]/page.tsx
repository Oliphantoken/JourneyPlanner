import Link from "next/link";
import { Suspense } from "react";
import EvidenceCard from "../../components/EvidenceCard";
import KnowBeforeYouGo from "../../components/KnowBeforeYouGo";
import OutageNotice from "../../components/OutageNotice";
import OutcomeChip from "../../components/OutcomeChip";
import StatusBadge from "../../components/StatusBadge";
import { ApiError, getStation, getStations } from "../../lib/api/client";
import type { StationDetail, StationListItemDTO } from "../../lib/api/types";
import { facilityTitle, noteTitle } from "../../lib/labels";

async function StationContent({ params }: { params: Promise<{ code: string }> }) {
  const { code } = await params;

  let detail: StationDetail | null = null;
  let summary: StationListItemDTO | undefined;
  let notFound = false;
  let error: string | null = null;

  // Only the data calls go inside try/catch. The JSX is built after it.
  try {
    const [d, list] = await Promise.all([getStation(code), getStations()]);
    detail = d;
    summary = list.find((s) => s.code === d.code);
  } catch (e) {
    if (e instanceof ApiError && e.isNotFound) {
      notFound = true;
    } else {
      error = e instanceof ApiError ? (e.detail ?? e.title) : "Something went wrong.";
    }
  }

  if (notFound || error || !detail) {
    return (
      <>
        <Link href="/stations" className="t-label">
          ‹ Back to stations
        </Link>
        <p role="alert" className="card t-body">
          {notFound ? "We could not find that station." : (error ?? "Something went wrong.")}
        </p>
      </>
    );
  }

  const outages = detail.facilities.flatMap((facility) => facility.outages.map((outage) => ({ facility, outage })));
  const hasRecords = detail.facilities.length > 0 || detail.platforms.length > 0 || detail.notes.length > 0;

  return (
    <>
      <Link href="/stations" className="t-label">
        ‹ Back
      </Link>

      <div className="stack">
        <p className="eyebrow">Station details</p>
        <h1 className="t-title">{detail.name}</h1>
        {detail.area && <p className="t-body t-muted">{detail.area}</p>}
        {summary && (
          <div style={{ display: "flex", flexWrap: "wrap", gap: "var(--space-2)" }}>
            <StatusBadge label={summary.label} />
            <OutcomeChip outcome={summary.outcome} />
          </div>
        )}
      </div>

      <OutageNotice items={outages} />

      <section className="card stack" aria-labelledby="access-heading">
        <h2 id="access-heading" className="t-heading">
          Station accessibility
        </h2>

        {hasRecords ? (
          <ul className="stack" style={{ margin: 0, padding: 0, listStyle: "none" }}>
            {detail.facilities.map((f) => (
              <EvidenceCard key={`f-${f.id}`} title={facilityTitle(f.type)} text={f.locationText} status={f.status} />
            ))}
            {detail.platforms.map((p) => (
              <EvidenceCard
                key={`p-${p.id}`}
                title={`Platform ${p.name}`}
                text={
                  p.gapMm !== null || p.stepMm !== null
                    ? [p.gapMm !== null ? `Gap ${p.gapMm} mm` : null, p.stepMm !== null ? `Step ${p.stepMm} mm` : null]
                        .filter(Boolean)
                        .join(" · ")
                    : null
                }
                status={p.status}
              />
            ))}
            {detail.notes.map((n) => (
              <EvidenceCard key={`n-${n.id}`} title={noteTitle(n.kind)} text={n.text} status={n.status} />
            ))}
          </ul>
        ) : (
          <p className="t-body">There are no records for this station. Its access information is Unknown.</p>
        )}

        <p className="t-caption t-muted">
          Source: Lagos Transit Accessibility Data Sheets (desk audit), citing the LAMATA January 2026 Customer
          Charter and field audits. An infrastructure audit is not live lift or ramp information.
        </p>

        <Link href={`/reports/new?station=${detail.code}`} className="btn btn-secondary">
          Report an elevator issue →
        </Link>
      </section>

      <KnowBeforeYouGo />
    </>
  );
}

export default function StationPage({ params }: { params: Promise<{ code: string }> }) {
  return (
    <div className="stack">
      <Suspense
        fallback={
          <p role="status" className="card t-body t-muted">
            Loading station…
          </p>
        }
      >
        <StationContent params={params} />
      </Suspense>
    </div>
  );
}
