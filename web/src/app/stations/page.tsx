import { Suspense } from "react";
import KnowBeforeYouGo from "../components/KnowBeforeYouGo";
import StationCard from "../components/StationCard";
import { ApiError, getStations } from "../lib/api/client";
import type { StationListItemDTO } from "../lib/api/types";

async function StationCards() {
  let stations: StationListItemDTO[] = [];
  let error: string | null = null;

  // Only the data call goes inside try/catch. The JSX is built after it.
  try {
    stations = await getStations();
  } catch (e) {
    error = e instanceof ApiError ? (e.detail ?? e.title) : "Something went wrong.";
  }

  if (error) {
    return (
      <p role="alert" className="card t-body">
        {error}
      </p>
    );
  }

  const first = stations[0];
  const last = stations[stations.length - 1];

  return (
    <>
      {first && last && (
        <p className="t-body t-muted">
          {first.name} ↔ {last.name} · {stations.length} stations
        </p>
      )}
      <ul className="stack" style={{ margin: 0, padding: 0, listStyle: "none" }}>
        {stations.map((s) => (
          <StationCard key={s.code} station={s} />
        ))}
      </ul>
    </>
  );
}

export default function StationsPage() {
  return (
    <div className="stack">
      <div>
        <p className="eyebrow">Lagos · Blue Line</p>
        <h1 className="t-title">Stations</h1>
      </div>
      <Suspense
        fallback={
          <p role="status" className="card t-body t-muted">
            Loading stations…
          </p>
        }
      >
        <StationCards />
      </Suspense>
      <KnowBeforeYouGo />
    </div>
  );
}
