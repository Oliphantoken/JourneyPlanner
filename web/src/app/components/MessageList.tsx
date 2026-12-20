import type { GuideMessageDTO } from "../lib/api/types";
import styles from "./MessageList.module.css";

/**
 * Warnings and cautions are always visible, and each names its severity in text.
 * Informational notes sit in a section the traveller can open.
 */
export default function MessageList({ messages }: { messages: GuideMessageDTO[] }) {
  const important = messages.filter((m) => m.severity !== "Info");
  const info = messages.filter((m) => m.severity === "Info");

  return (
    <>
      {important.length > 0 && (
        <ul className={styles.list}>
          {important.map((m, i) => (
            <li
              key={`${m.kind}-${m.stationCode}-${i}`}
              className={m.severity === "Warning" ? styles.warning : styles.caution}
            >
              <span className={styles.tag}>{m.severity}</span>
              <span className="t-body">{m.text}</span>
            </li>
          ))}
        </ul>
      )}

      {info.length > 0 && (
        <details className={styles.details}>
          <summary className="t-label">Station notes ({info.length})</summary>
          <ul className={styles.notes}>
            {info.map((m, i) => (
              <li key={`${m.kind}-${m.stationCode}-${i}`} className="t-body">
                {m.text}
              </li>
            ))}
          </ul>
        </details>
      )}
    </>
  );
}
