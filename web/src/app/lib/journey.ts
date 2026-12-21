import type { StepFreeOutcome } from "./api/types";

export type SearchParams = Record<string, string | string[] | undefined>;

export const firstParam = (value: string | string[] | undefined) => (Array.isArray(value) ? value[0] : value);

/** Short phrase for each step-free outcome. It describes what the records say, never "accessible". */
export const OUTCOME_TEXT: Record<StepFreeOutcome, string> = {
  Documented: "Listed in station records",
  NeedsCheck: "Needs a fresh check",
  Unknown: "Not enough information",
  NoSuitableRoute: "No suitable step-free route",
};

export interface JourneyParams {
  from?: string;
  to?: string;
  stepFree: boolean;
}

/**
 * Reads the journey from the URL. A fresh visit defaults to step-free on.
 * Once a journey is in the URL, a missing stepFree means the box was unticked.
 */
export function readJourneyParams(params: SearchParams): JourneyParams {
  const from = firstParam(params.from)?.trim().toUpperCase() || undefined;
  const to = firstParam(params.to)?.trim().toUpperCase() || undefined;
  const raw = firstParam(params.stepFree);
  const stepFree = raw === undefined ? !(from || to) : raw === "true";
  return { from, to, stepFree };
}

export function journeyQuery({ from, to, stepFree }: JourneyParams): string {
  const query = new URLSearchParams();
  if (from) query.set("from", from);
  if (to) query.set("to", to);
  query.set("stepFree", String(stepFree));
  return query.toString();
}

/** "DeskAudit" becomes "desk audit". */
export function humanise(pascal: string): string {
  return pascal.replace(/(?<!^)([A-Z])/g, " $1").toLowerCase();
}
