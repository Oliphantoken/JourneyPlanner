import MessageList from "./MessageList";
import OutcomeChip from "./OutcomeChip";
import StatusBadge from "./StatusBadge";
import { formatDate } from "../lib/format";
import { humanise } from "../lib/journey";
import type { JourneyResponseDTO } from "../lib/api/types";
import styles from "./AccessSummary.module.css";

/** The step-free finding for a journey: label, outcome, headline, sources, and messages. */
export default function AccessSummary({ result }: { result: JourneyResponseDTO }) {
  const { stepFree, guide } = result;
  const messages = guide.messages.filter((m) => m.kind !== "Source");

  return (
    <div className="stack">
      {stepFree && (
        <div className={styles.status}>
          <StatusBadge label={stepFree.label} />
          <OutcomeChip outcome={stepFree.outcome} />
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

      <p className="t-caption t-muted">{guide.disclaimer}</p>
    </div>
  );
}
