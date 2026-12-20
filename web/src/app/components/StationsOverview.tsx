import type { StationListItemDTO } from "../lib/api/types";
import styles from "./StationsOverview.module.css";

/** The line's stations in order. The rows become links to station pages in Step 21. */
export default function StationsOverview({ stations }: { stations: StationListItemDTO[] }) {
  if (stations.length === 0) return null;

  const first = stations[0];
  const last = stations[stations.length - 1];

  return (
    <section className="card" aria-labelledby="stations-heading">
      <h2 id="stations-heading" className="t-heading">
        {first.lineName} stations
      </h2>
      <p className="t-caption t-muted">
        {first.name} ↔ {last.name} · {stations.length} stations
      </p>
      <ol className={styles.list}>
        {stations.map((s) => (
          <li key={s.code} className={styles.item}>
            {s.name}
          </li>
        ))}
      </ol>
    </section>
  );
}
