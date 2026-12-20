import Link from "next/link";
import { Suspense } from "react";
import JourneyResultCard from "@/app/components/JourneyResultCard";
import KnowBeforeYouGo from "@/app/components/KnowBeforeYouGo";
import { ApiError, planJourney } from "../lib/api/client";
import type { JourneyResponseDTO } from "../lib/api/types";
import { journeyQuery, readJourneyParams, type SearchParams } from "../lib/journey";

async function JourneyResults({ searchParams }: { searchParams: Promise<SearchParams> }) {
  const params = readJourneyParams(await searchParams);
  const editHref = `/?${journeyQuery(params)}`;

  let result: JourneyResponseDTO | null = null;
  let error: string | null = null;

  if (!params.from || !params.to) {
    error = "Choose a starting station and a destination.";
  } else {
    // Only the data call goes inside try/catch. The JSX is built after it.
    try {
      result = await planJourney(params.from, params.to, params.stepFree);
    } catch (e) {
      error = e instanceof ApiError ? (e.detail ?? e.title) : "Something went wrong.";
    }
  }

  return (
    <>
      <Link href={editHref} className="t-label">
        ‹ Edit journey
      </Link>
      <div>
        <p className="eyebrow">Plan journey</p>
        <h1 className="t-title">Journey results</h1>
      </div>

      {error || !result ? (
        <p role="alert" className="card t-body">
          {error ?? "Something went wrong."}
        </p>
      ) : (
        <JourneyResultCard result={result} />
      )}
    </>
  );
}

export default function JourneyPage({ searchParams }: { searchParams: Promise<SearchParams> }) {
  return (
    <div className="stack">
      <Suspense
        fallback={
          <p role="status" className="card t-body t-muted">
            Finding your journey…
          </p>
        }
      >
        <JourneyResults searchParams={searchParams} />
      </Suspense>
      <KnowBeforeYouGo />
    </div>
  );
}
