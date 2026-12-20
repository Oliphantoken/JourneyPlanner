import { Suspense } from "react";
import KnowBeforeYouGo from "@/components/KnowBeforeYouGo";
import { ApiError, getStations } from "./lib/api/client";
import type { StationListItemDTO } from "./lib/api/types";

// Placeholder: the journey form arrives in Step 20. This list proves the API connection.
async function StationList() {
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
      <p role="alert" className="t-body">
        {error}
      </p>
    );
  }

  return (
    <ol className="t-body">
      {stations.map((s) => (
        <li key={s.code}>
          {s.name} ({s.label})
        </li>
      ))}
    </ol>
  );
}

export default function PlanJourneyPage() {
  return (
    <div className="stack">
      <div>
        <p className="eyebrow">Lagos · Blue Line</p>
        <h1 className="t-title">Plan a journey</h1>
      </div>

      <section className="card" aria-labelledby="connection-heading">
        <h2 id="connection-heading" className="t-heading">
          Blue Line stations
        </h2>
        <Suspense
          fallback={
            <p role="status" className="t-body t-muted">
              Loading stations…
            </p>
          }
        >
          <StationList />
        </Suspense>
      </section>

      <KnowBeforeYouGo />
    </div>
  );
}
