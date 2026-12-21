import StationLine from "./StationLine";
import type { StationListItemDTO } from "../lib/api/types";

/** The line's stations in order, each linking to its station page. */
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
      <StationLine items={stations} />
    </section>
  );
}
