import StatusBadge from "./StatusBadge";
import { formatDate } from "../lib/format";
import { humanise } from "../lib/journey";
import type { StatusDTO } from "../lib/api/types";
import styles from "./EvidenceCard.module.css";

interface Props {
  title: string;
  text?: string | null;
  status: StatusDTO;
}

/** One record about a station, with its trust label, source and check date. */
export default function EvidenceCard({ title, text, status }: Props) {
  return (
    <li className={styles.card}>
      <div className={styles.head}>
        <h3 className="t-label">{title}</h3>
        <StatusBadge label={status.label} />
      </div>
      {text && <p className="t-body">{text}</p>}
      {status.present === false && <p className="t-body">Records say this is not present.</p>}
      {status.hasConflict && <p className="t-body">A newer report disagrees with the verified record.</p>}
      <p className="t-caption t-muted">
        {status.source && status.checkedAtUtc
          ? `Source: ${humanise(status.source)}, checked ${formatDate(status.checkedAtUtc)}`
          : "No source available"}
      </p>
    </li>
  );
}
