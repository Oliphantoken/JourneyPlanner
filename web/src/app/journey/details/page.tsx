import Link from "next/link";
import { Suspense } from "react";
import AccessSummary from "../../components/AccessSummary";
import KnowBeforeYouGo from "../../components/KnowBeforeYouGo";
import StationLine from "../../components/StationLine";
import { ApiError, planJourney } from "../../lib/api/client";
import type { JourneyResponseDTO } from "../../lib/api/types";
import { journeyQuery, readJourneyParams, type SearchParams } from "../../lib/journey";
import styles from "./details.module.css";

async function RouteDetails({ searchParams }: { searchParams: Promise<SearchParams> }) {
  const params = readJourneyParams(await searchParams);
  const backHref = `/journey?${journeyQuery(params)}`;

  let result: JourneyResponseDTO | null = null;
  let error: string | null = null;

  if (!params.from || !params.to) {
    error = "Choose a starting station and a destination.";
  } else {
    // Only the data call goes inside try/catch. The JSX is built after it.
    try {
      result = await planJourney(params.from, params.to, params.stepFree);
    } catch (e) {
      error = e instanceof ApiError ? (e.detail ?? e.title) : "Something went wrong.";
    }
  }

  return (
    <>
      <Link href={backHref} className="t-label">
        ‹ Back to results
      </Link>
      <div>
        <p className="eyebrow">Plan journey</p>
        <h1 className="t-title">Route details</h1>
      </div>

      {error || !result ? (
        <p role="alert" className="card t-body">
          {error ?? "Something went wrong."}
        </p>
      ) : (
        <>
          <section className="card" aria-labelledby="directions-heading">
            <h2 id="directions-heading" className="t-heading">
              Directions in plain language
            </h2>
            <p className="t-caption t-muted">Directions · Check station access before you travel.</p>
            <ol className={styles.steps}>
              {result.guide.steps.map((step) => (
                <li key={step.order} className={styles.step}>
                  <span className={styles.number} aria-hidden="true">
                    {step.order}
                  </span>
                  <div>
                    <h3 className="t-label">{step.title}</h3>
                    <p className="t-body">{step.text}</p>
                  </div>
                </li>
              ))}
            </ol>
          </section>

          <section className="card" aria-labelledby="stops-heading">
            <h2 id="stops-heading" className="t-label">
              Stations on this route
            </h2>
            <StationLine items={result.plan.stops} />
          </section>

          <section className="card stack" aria-labelledby="summary-heading">
            <h2 id="summary-heading" className="t-heading">
              {result.plan.from.name} → {result.plan.to.name}
            </h2>
            <AccessSummary result={result} />
          </section>
        </>
      )}
    </>
  );
}

export default function RouteDetailsPage({ searchParams }: { searchParams: Promise<SearchParams> }) {
  return (
    <div className="stack">
      <Suspense
        fallback={
          <p role="status" className="card t-body t-muted">
            Loading directions…
          </p>
        }
      >
        <RouteDetails searchParams={searchParams} />
      </Suspense>
      <KnowBeforeYouGo />
    </div>
  );
}
