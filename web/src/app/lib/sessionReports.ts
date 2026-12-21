import type { OutageIssue, StatusLabel } from "./api/types";

/** A report the traveller saved in this browser session. Their own text is kept here only. */
export interface SessionReport {
  id: number;
  stationCode: string;
  stationName: string;
  facilityType: string;
  locationText: string | null;
  issue: OutageIssue;
  label: StatusLabel;
  reportedAtUtc: string;
  note: string | null;
}

const KEY = "openroute.sessionReports";
const EMPTY = "[]";
const MAX_KEPT = 20;

const listeners = new Set<() => void>();

export function subscribeSessionReports(callback: () => void): () => void {
  listeners.add(callback);
  return () => {
    listeners.delete(callback);
  };
}

/** The raw stored text. A string stays equal between reads, which keeps React from re-rendering needlessly. */
export function getSessionReportsSnapshot(): string {
  try {
    return window.sessionStorage.getItem(KEY) ?? EMPTY;
  } catch {
    return EMPTY;
  }
}

export function getSessionReportsServerSnapshot(): string {
  return EMPTY;
}

export function parseSessionReports(raw: string): SessionReport[] {
  try {
    const value: unknown = JSON.parse(raw);
    return Array.isArray(value) ? (value as SessionReport[]) : [];
  } catch {
    return [];
  }
}

export function addSessionReport(report: SessionReport): void {
  const list = [report, ...parseSessionReports(getSessionReportsSnapshot())].slice(0, MAX_KEPT);
  try {
    window.sessionStorage.setItem(KEY, JSON.stringify(list));
  } catch {
    // Storage may be blocked. The report is already saved by the API, so nothing is lost.
  }
  listeners.forEach((listener) => listener());
}
