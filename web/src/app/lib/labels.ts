import type { FacilityDTO, OutageIssue } from "./api/types";
import { humanise } from "./journey";

const FACILITY_TITLES: Record<string, string> = {
  Lift: "Elevator",
  Ramp: "Ramp",
  StepFreeEntrance: "Step-free entrance",
  AccessibleToilet: "Accessible toilet",
  StaffAssistance: "Staff assistance",
  PlatformTrainGap: "Platform-train gap",
};

const NOTE_TITLES: Record<string, string> = {
  EntranceNote: "Entrance",
  AccessNote: "Access",
  DetourWarning: "Detour warning",
  LevelBoarding: "Level boarding",
};

const ISSUE_TEXT: Record<OutageIssue, string> = {
  OutOfService: "Out of service",
  PartlyWorking: "Partly working",
  Other: "Other problem",
};

function sentenceCase(text: string): string {
  return text.charAt(0).toUpperCase() + text.slice(1);
}

/** "Lift" is shown as "Elevator", matching the research sheet and the screens. */
export function facilityTitle(type: string): string {
  return FACILITY_TITLES[type] ?? sentenceCase(humanise(type));
}

export function noteTitle(kind: string): string {
  return NOTE_TITLES[kind] ?? sentenceCase(humanise(kind));
}

export function issueText(issue: OutageIssue): string {
  return ISSUE_TEXT[issue];
}

/** Hours until an unconfirmed report is marked stale. It must match the outage limit in the API settings. */
export const OUTAGE_STALE_HOURS = 48;

/** The facility types a traveller can report. They match the API's rule. */
const REPORTABLE_TYPES = ["Lift", "Ramp", "StepFreeEntrance"];

export interface ReportableFacility {
  id: number;
  type: string;
  locationText: string | null;
}

export function reportableFacilities(facilities: FacilityDTO[]): ReportableFacility[] {
  return facilities
    .filter((f) => REPORTABLE_TYPES.includes(f.type))
    .map((f) => ({ id: f.id, type: f.type, locationText: f.locationText }));
}
