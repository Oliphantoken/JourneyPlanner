import Link from "next/link";
import AccessSummary from "./AccessSummary";
import RouteMap from "./RouteMap";
import { journeyQuery } from "../lib/journey";
import type { JourneyResponseDTO } from "../lib/api/types";

export default function JourneyResultCard({ result }: { result: JourneyResponseDTO }) {
  const { plan, stepFree } = result;

  const detailsQuery = journeyQuery({ from: plan.from.code, to: plan.to.code, stepFree: stepFree !== null });
  const stops = `${plan.stopCount} ${plan.stopCount === 1 ? "stop" : "stops"}`;
  const minutes = plan.totalMinutes === null ? "" : ` · ${plan.totalMinutes} minutes`;

  const blockedCodes =
    stepFree?.stations.filter((s) => s.issues.some((i) => i.code === "OpenOutage")).map((s) => s.stationCode) ?? [];

  return (
    <article className="card stack" aria-labelledby="result-title">
      <p className="eyebrow">{plan.lineName}</p>
      <h2 id="result-title" className="t-heading">
        {plan.from.name} → {plan.to.name}
      </h2>
      <p className="t-caption t-muted">
        {plan.lineName} · No transfers · {stops} · {plan.direction}
        {minutes}
      </p>

      <AccessSummary result={result} />

      <Link className="btn btn-primary" href={`/journey/details?${detailsQuery}`}>
        View directions →
      </Link>

      <RouteMap stops={plan.stops} blockedCodes={blockedCodes} />
    </article>
  );
}
