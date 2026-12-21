import { Suspense } from "react";
import KnowBeforeYouGo from "../../components/KnowBeforeYouGo";
import ReportForm from "../../components/ReportForm";
import { ApiError, getStation, getStations } from "../../lib/api/client";
import { firstParam, type SearchParams } from "../../lib/journey";
import { reportableFacilities, type ReportableFacility } from "../../lib/labels";

async function NewReportSection({ searchParams }: { searchParams: Promise<SearchParams> }) {
  const requested = firstParam((await searchParams).station)?.trim().toUpperCase();

  let stations: { code: string; name: string }[] = [];
  let initialStation = "";
  let initialFacilities: ReportableFacility[] = [];
  let error: string | null = null;

  // Only the data calls go inside try/catch. The JSX is built after it.
  try {
    const list = await getStations();
    stations = list.map((s) => ({ code: s.code, name: s.name }));

    if (requested && list.some((s) => s.code === requested)) {
      const detail = await getStation(requested);
      initialStation = requested;
      initialFacilities = reportableFacilities(detail.facilities);
    }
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

  return <ReportForm stations={stations} initialStationCode={initialStation} initialFacilities={initialFacilities} />;
}

export default function NewReportPage({ searchParams }: { searchParams: Promise<SearchParams> }) {
  return (
    <div className="stack">
      <Suspense
        fallback={
          <p role="status" className="card t-body t-muted">
            Loading the report form…
          </p>
        }
      >
        <NewReportSection searchParams={searchParams} />
      </Suspense>
      <KnowBeforeYouGo />
    </div>
  );
}
