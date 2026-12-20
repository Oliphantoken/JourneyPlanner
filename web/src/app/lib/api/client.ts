import type {
  JourneyResponseDTO,
  OutageListItemDTO,
  OutageReceiptDTO,
  ReportOutageRequestDTO,
  StationDetail,
  StationListItemDTO,
} from "./types";

const BASE_URL = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5000";

/** An error from the API, with a message that is safe to show to a traveller. */
export class ApiError extends Error {
  constructor(
    public status: number,
    public title: string,
    public detail?: string,
    public fieldErrors?: Record<string, string[]>,
  ) {
    super(detail ?? title);
  }

  get isRateLimited() {
    return this.status === 429;
  }

  get isNotFound() {
    return this.status === 404;
  }
}

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  let res: Response;
  try {
    res = await fetch(`${BASE_URL}${path}`, {
      ...init,
      cache: "no-store",
      headers: {
        Accept: "application/json",
        ...(init?.body ? { "Content-Type": "application/json" } : {}),
        ...init?.headers,
      },
    });
  } catch {
    throw new ApiError(0, "Cannot reach the service", "Check your connection and try again.");
  }

  if (res.ok) {
    return (await res.json()) as T;
  }

  if (res.status === 429) {
    throw new ApiError(
      429,
      "Too many reports",
      "You have sent several reports recently. Please try again later.",
    );
  }

  try {
    const problem = await res.json();
    throw new ApiError(res.status, problem.title ?? "Something went wrong", problem.detail, problem.errors);
  } catch (e) {
    if (e instanceof ApiError) throw e;
    throw new ApiError(res.status, "Something went wrong", "Please try again.");
  }
}

export function getStations() {
  return request<StationListItemDTO[]>("/api/stations");
}

export function getStation(code: string) {
  return request<StationDetail>(`/api/stations/${encodeURIComponent(code)}`);
}

export function planJourney(from: string, to: string, stepFree = true) {
  const query = new URLSearchParams({ from, to, stepFree: String(stepFree) });
  return request<JourneyResponseDTO>(`/api/journeys?${query}`);
}

export function reportOutage(body: ReportOutageRequestDTO) {
  return request<OutageReceiptDTO>("/api/outage-reports", {
    method: "POST",
    body: JSON.stringify(body),
  });
}

export function listOutages(station?: string) {
  const query = station ? `?station=${encodeURIComponent(station)}` : "";
  return request<OutageListItemDTO[]>(`/api/outage-reports${query}`);
}
