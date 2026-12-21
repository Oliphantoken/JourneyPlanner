import type { OutageIssue } from "./api/types";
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
