import Link from "next/link";
import StatusBadge from "./StatusBadge";
import type { StationListItemDTO } from "../lib/api/types";
import styles from "./StationCard.module.css";

export default function StationCard({ station }: { station: StationListItemDTO }) {
  const outage =
    station.openOutageCount > 0
      ? `${station.openOutageCount} open outage ${station.openOutageCount === 1 ? "report" : "reports"}${
          station.hasSampleOutage ? " · Sample" : ""
        }`
      : null;

  return (
    <li>
      <Link href={`/stations/${station.code}`} className={styles.card}>
        <span className={styles.body}>
          <span className="t-heading">{station.name}</span>
          {station.area && <span className="t-caption t-muted">{station.area}</span>}
          <span className={styles.badges}>
            <StatusBadge label={station.label} />
            {outage && <span className={styles.outage}>{outage}</span>}
          </span>
        </span>
        <span aria-hidden="true" className={styles.chevron}>
          ›
        </span>
      </Link>
    </li>
  );
}
