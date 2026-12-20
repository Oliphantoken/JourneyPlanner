import type { StatusLabel } from "../app/lib/api/types";
import styles from "./StatusBadge.module.css";

const TEXT: Record<StatusLabel, string> = {
  Verified: "Verified",
  Reported: "Reported",
  Stale: "Stale · needs a fresh check",
  Unknown: "Unknown",
};

/**
 * Shows a trust label as text, never by colour alone.
 * Never renders the word "accessible": the label names how reliable the record is.
 */
export default function StatusBadge({ label }: { label: StatusLabel }) {
  return <span className={`${styles.badge} ${styles[label.toLowerCase()]}`}>{TEXT[label]}</span>;
}
