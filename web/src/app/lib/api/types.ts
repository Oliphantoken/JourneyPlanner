// Types for the OpenRoute API. They mirror the DTOs in the .NET project, in camelCase.

export type StatusLabel = "Verified" | "Reported" | "Stale" | "Unknown";
export type StepFreeOutcome = "Documented" | "NeedsCheck" | "Unknown" | "NoSuitableRoute";
export type MessageSeverity = "Info" | "Caution" | "Warning";
export type LegKind = "EnterStation" | "Ride" | "ExitStation";
export type OutageIssue = "OutOfService" | "PartlyWorking" | "Other";
export type StepFreeIssueCode =
  | "NoStepFreeFacilityData"
  | "FacilityNotPresent"
  | "OpenOutage"
  | "ReportedOutage"
  | "StaleEvidence"
  | "UnknownEvidence"
  | "ConflictingEvidence";

export interface StatusDTO {
  label: StatusLabel;
  reason: string;
  source: string | null;
  checkedAtUtc: string | null;
  ageHours: number | null;
  present: boolean | null;
  hasConflict: boolean;
}

export interface OutageDTO {
  id: number;
  label: StatusLabel;
  reason: string;
  issue: OutageIssue;
  reportedAtUtc: string;
  ageHours: number;
  isSample: boolean;
  affectsRouting: boolean;
}

export interface StationNoteDTO {
  id: number;
  kind: string;
  text: string;
  status: StatusDTO;
}

export interface PlatformDTO {
  id: number;
  name: string;
  direction: string | null;
  gapMm: number | null;
  stepMm: number | null;
  status: StatusDTO;
}

export interface FacilityDTO {
  id: number;
  type: string;
  count: number | null;
  locationText: string | null;
  fromLevel: string | null;
  toLevel: string | null;
  platformId: number | null;
  status: StatusDTO;
  outages: OutageDTO[];
}

export interface StationLineDTO {
  name: string;
  colour: string;
  sequence: number;
}

export interface StationListItemDTO {
  code: string;
  name: string;
  sequence: number;
  lineName: string;
  lineColour: string;
  area: string | null;
  label: StatusLabel;
  outcome: StepFreeOutcome;
  openOutageCount: number;
  hasSampleOutage: boolean;
}

export interface StationDetail {
  code: string;
  name: string;
  lines: StationLineDTO[];
  platforms: PlatformDTO[];
  facilities: FacilityDTO[];
  notes: StationNoteDTO[];
  area: string | null;
}

export interface StopRef {
  code: string;
  name: string;
  sequence: number;
}

export interface JourneyLeg {
  order: number;
  kind: LegKind;
  stationCode: string;
  stationName: string;
  toStationCode: string | null;
  toStationName: string | null;
  stopCount: number | null;
  minutes: number | null;
}

export interface JourneyPlan {
  lineName: string;
  lineColour: string;
  direction: string;
  from: StopRef;
  to: StopRef;
  stops: StopRef[];
  stopCount: number;
  totalMinutes: number | null;
  legs: JourneyLeg[];
}

export interface StepFreeIssue {
  code: StepFreeIssueCode;
  facilityType: string | null;
  locationText: string | null;
  source: string | null;
  checkedAtUtc: string | null;
}

export interface StepFreeFacility {
  type: string;
  locationText: string | null;
  label: StatusLabel;
}

export interface StationAssessment {
  role: "Origin" | "Destination";
  stationCode: string;
  stationName: string;
  outcome: StepFreeOutcome;
  label: StatusLabel;
  source: string | null;
  checkedAtUtc: string | null;
  ageHours: number | null;
  issues: StepFreeIssue[];
  notes: StationNoteDTO[];
  facilities: StepFreeFacility[];
}

export interface StepFreeAssessment {
  outcome: StepFreeOutcome;
  label: StatusLabel;
  stations: StationAssessment[];
}

export interface GuideStepDTO {
  order: number;
  kind: LegKind;
  stationCode: string;
  title: string;
  text: string;
}

export interface GuideMessageDTO {
  severity: MessageSeverity;
  kind: string;
  stationCode: string | null;
  text: string;
}

export interface JourneyGuideDTO {
  headline: string;
  outcome: StepFreeOutcome | null;
  label: StatusLabel | null;
  steps: GuideStepDTO[];
  messages: GuideMessageDTO[];
  disclaimer: string;
}

export interface JourneyResponseDTO {
  plan: JourneyPlan;
  stepFree: StepFreeAssessment | null;
  guide: JourneyGuideDTO;
}

export interface ReportOutageRequestDTO {
  facilityId: number;
  issue: OutageIssue;
  note?: string;
}

export interface OutageReceiptDTO {
  outage: OutageDTO;
  stationCode: string;
  stationName: string;
  facilityType: string;
}

export interface OutageListItemDTO {
  id: number;
  stationCode: string;
  stationName: string;
  facilityId: number;
  facilityType: string;
  facilityLocation: string | null;
  issue: OutageIssue;
  label: StatusLabel;
  reason: string;
  source: string;
  reportedAtUtc: string;
  ageHours: number;
  isSample: boolean;
  affectsRouting: boolean;
}
