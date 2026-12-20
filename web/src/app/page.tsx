import { Suspense } from "react";
import HeroCard from "@/app/components/HeroCard";
import KnowBeforeYouGo from "@/app/components/KnowBeforeYouGo";
import PlanJourneyForm from "@/app/components/PlanJourneyForm";
import StationsOverview from "@/app/components/StationsOverview";
import { ApiError, getStations } from "./lib/api/client";
import type { StationListItemDTO } from "./lib/api/types";
import { readJourneyParams, type SearchParams } from "./lib/journey";

async function PlanJourneySection({ searchParams }: { searchParams: Promise<SearchParams> }) {
  const { from, to, stepFree } = readJourneyParams(await searchParams);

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

  return (
    <>
      <PlanJourneyForm stations={stations} from={from} to={to} stepFree={stepFree} />
      <StationsOverview stations={stations} />
    </>
  );
}

export default function PlanJourneyPage({ searchParams }: { searchParams: Promise<SearchParams> }) {
  return (
    <div className="stack">
      <HeroCard />
      <Suspense
        fallback={
          <p role="status" className="card t-body t-muted">
            Loading stations…
          </p>
        }
      >
        <PlanJourneySection searchParams={searchParams} />
      </Suspense>
      <KnowBeforeYouGo />
    </div>
  );
}
