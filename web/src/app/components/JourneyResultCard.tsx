import Link from "next/link";
import MessageList from "./MessageList";
import RouteMap from "./RouteMap";
import StatusBadge from "./StatusBadge";
import { formatDate } from "../lib/format";
import { OUTCOME_TEXT, humanise, journeyQuery } from "../lib/journey";
import type { JourneyResponseDTO } from "../lib/api/types";
import styles from "./JourneyResultCard.module.css";

export default function JourneyResultCard({ result }: { result: JourneyResponseDTO }) {
  const { plan, stepFree, guide } = result;

  const detailsQuery = journeyQuery({ from: plan.from.code, to: plan.to.code, stepFree: stepFree !== null });
  const stops = `${plan.stopCount} ${plan.stopCount === 1 ? "stop" : "stops"}`;
  const minutes = plan.totalMinutes === null ? "" : ` · ${plan.totalMinutes} minutes`;

  const blockedCodes =
    stepFree?.stations.filter((s) => s.issues.some((i) => i.code === "OpenOutage")).map((s) => s.stationCode) ?? [];

  const messages = guide.messages.filter((m) => m.kind !== "Source");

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

      {stepFree && (
        <div className={styles.status}>
          <StatusBadge label={stepFree.label} />
          <span className={`${styles.outcome} ${styles[stepFree.outcome]}`}>{OUTCOME_TEXT[stepFree.outcome]}</span>
        </div>
      )}

      <p className="t-body">{guide.headline}</p>

      {stepFree && (
        <ul className={styles.evidence} aria-label="Where this information comes from">
          {stepFree.stations.map((s) => (
            <li key={s.role}>
              <span className="t-label">{s.stationName}</span> · {s.label}
              <span className="t-caption t-muted">
                {s.source && s.checkedAtUtc
                  ? ` · Source: ${humanise(s.source)}, checked ${formatDate(s.checkedAtUtc)}`
                  : " · No source available"}
              </span>
            </li>
          ))}
        </ul>
      )}

      <MessageList messages={messages} />

      <Link className="btn btn-primary" href={`/journey/details?${detailsQuery}`}>
        View directions →
      </Link>

      <RouteMap stops={plan.stops} blockedCodes={blockedCodes} />

      <p className="t-caption t-muted">{guide.disclaimer}</p>
    </article>
  );
}
