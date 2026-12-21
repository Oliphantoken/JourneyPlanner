"use client";

import Link from "next/link";
import { useEffect, useRef, useState } from "react";
import { ApiError, getStation, reportOutage } from "../lib/api/client";
import type { OutageIssue } from "../lib/api/types";
import {
  OUTAGE_STALE_HOURS,
  facilityTitle,
  issueText,
  reportableFacilities,
  type ReportableFacility,
} from "../lib/labels";
import { addSessionReport, type SessionReport } from "../lib/sessionReports";
import styles from "./ReportForm.module.css";

const MAX_NOTE = 300;
const ISSUES: OutageIssue[] = ["OutOfService", "PartlyWorking", "Other"];

interface Errors {
  station?: string;
  facility?: string;
  issue?: string;
  note?: string;
}

interface Props {
  stations: { code: string; name: string }[];
  initialStationCode: string;
  initialFacilities: ReportableFacility[];
}

export default function ReportForm({ stations, initialStationCode, initialFacilities }: Props) {
  const [stationCode, setStationCode] = useState(initialStationCode);
  const [facilities, setFacilities] = useState(initialFacilities);
  const [facilityId, setFacilityId] = useState(initialFacilities.length === 1 ? String(initialFacilities[0].id) : "");
  const [loadingFacilities, setLoadingFacilities] = useState(false);
  const [issue, setIssue] = useState("");
  const [note, setNote] = useState("");
  const [errors, setErrors] = useState<Errors>({});
  const [formError, setFormError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);
  const [saved, setSaved] = useState<SessionReport | null>(null);

  const headingRef = useRef<HTMLHeadingElement>(null);
  const latestStation = useRef(initialStationCode);

  // Move focus to the heading when the report is saved, so screen readers announce it.
  useEffect(() => {
    if (saved) headingRef.current?.focus();
  }, [saved]);

  async function handleStationChange(code: string) {
    latestStation.current = code;
    setStationCode(code);
    setFacilityId("");
    setFacilities([]);
    setFormError(null);
    setErrors((prev) => ({ ...prev, station: undefined, facility: undefined }));
    if (!code) return;

    setLoadingFacilities(true);
    let list: ReportableFacility[] = [];
    let message: string | null = null;

    try {
      const detail = await getStation(code);
      list = reportableFacilities(detail.facilities);
    } catch (e) {
      message = e instanceof ApiError ? (e.detail ?? e.title) : "Something went wrong.";
    }

    if (latestStation.current !== code) return;
    setLoadingFacilities(false);

    if (message) {
      setFormError(message);
      return;
    }
    setFacilities(list);
    if (list.length === 1) setFacilityId(String(list[0].id));
  }

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const found: Errors = {};
    if (!stationCode) found.station = "Choose a station.";
    if (!facilityId) found.facility = "Choose which facility.";
    if (!issue) found.issue = "Choose what is wrong.";
    if (note.trim().length > MAX_NOTE) found.note = `Keep the description to ${MAX_NOTE} characters or fewer.`;

    setErrors(found);
    setFormError(null);
    if (Object.keys(found).length > 0) return;

    setSubmitting(true);
    let report: SessionReport | null = null;
    let fieldErrors: Errors = {};
    let message: string | null = null;

    try {
      const receipt = await reportOutage({
        facilityId: Number(facilityId),
        issue: issue as OutageIssue,
        note: note.trim() || undefined,
      });
      const chosen = facilities.find((f) => String(f.id) === facilityId);
      report = {
        id: receipt.outage.id,
        stationCode: receipt.stationCode,
        stationName: receipt.stationName,
        facilityType: receipt.facilityType,
        locationText: chosen?.locationText ?? null,
        issue: receipt.outage.issue,
        label: receipt.outage.label,
        reportedAtUtc: receipt.outage.reportedAtUtc,
        note: note.trim() || null,
      };
    } catch (e) {
      if (e instanceof ApiError) {
        const api = e.fieldErrors ?? {};
        fieldErrors = { facility: api.facilityId?.[0], issue: api.issue?.[0], note: api.note?.[0] };
        message = Object.values(fieldErrors).some(Boolean)
          ? "Some details need fixing before the report can be saved."
          : (e.detail ?? e.title);
      } else {
        message = "Something went wrong.";
      }
    }

    setSubmitting(false);

    if (report) {
      addSessionReport(report);
      setSaved(report);
      return;
    }
    setErrors(fieldErrors);
    setFormError(message);
  }

  function reportAnother() {
    setSaved(null);
    setIssue("");
    setNote("");
    setErrors({});
    setFormError(null);
    setFacilityId(facilities.length === 1 ? String(facilities[0].id) : "");
  }

  if (saved) {
    return (
      <div className="stack">
        <div>
          <p className="eyebrow">Community access</p>
          <h1 ref={headingRef} tabIndex={-1} className="t-title">
            Report saved
          </h1>
        </div>

        <section className="card stack" aria-labelledby="saved-heading">
          <span className={styles.check} aria-hidden="true">
            ✓
          </span>
          <h2 id="saved-heading" className="t-heading">
            Saved as a community report
          </h2>
          <p className="t-body">
            {facilityTitle(saved.facilityType)} at {saved.stationName}: {issueText(saved.issue)}.
          </p>
          <p className="t-body">
            {`It shows as an unconfirmed community report and is marked stale after ${OUTAGE_STALE_HOURS} hours. It has not been sent to the operator.`}
          </p>
          <Link href="/reports" className="btn btn-primary">
            View reports →
          </Link>
          <button type="button" className="btn btn-secondary" onClick={reportAnother}>
            Report another issue
          </button>
        </section>
      </div>
    );
  }

  return (
    <div className="stack">
      <div>
        <p className="eyebrow">Community access</p>
        <h1 ref={headingRef} tabIndex={-1} className="t-title">
          Report an issue
        </h1>
      </div>

      <form onSubmit={handleSubmit} noValidate className="card" aria-label="Report an issue">
        <p className="t-body">
          {`Do not include names, phone numbers or email addresses. Your report is saved in the app and shown as an unconfirmed community report. It is not sent to the operator.`}
        </p>

        {formError && (
          <p role="alert" className={styles.formError}>
            {formError}
          </p>
        )}

        <div className={styles.group}>
          <label htmlFor="station" className="t-label">
            Station
          </label>
          <select
            id="station"
            className="field"
            value={stationCode}
            onChange={(e) => handleStationChange(e.target.value)}
            aria-invalid={errors.station ? true : undefined}
            aria-describedby={errors.station ? "station-error" : undefined}
          >
            <option value="">Choose a station</option>
            {stations.map((s) => (
              <option key={s.code} value={s.code}>
                {s.name}
              </option>
            ))}
          </select>
          {errors.station && (
            <p id="station-error" className={styles.error}>
              {errors.station}
            </p>
          )}
        </div>

        <div className={styles.group}>
          <label htmlFor="issue" className="t-label">
            Issue
          </label>
          <select
            id="issue"
            className="field"
            value={issue}
            onChange={(e) => setIssue(e.target.value)}
            aria-invalid={errors.issue ? true : undefined}
            aria-describedby={errors.issue ? "issue-error" : undefined}
          >
            <option value="">Choose what is wrong</option>
            {ISSUES.map((i) => (
              <option key={i} value={i}>
                {issueText(i)}
              </option>
            ))}
          </select>
          {errors.issue && (
            <p id="issue-error" className={styles.error}>
              {errors.issue}
            </p>
          )}
        </div>

        <div className={styles.group}>
          <label htmlFor="facility" className="t-label">
            Which facility?
          </label>
          <select
            id="facility"
            className="field"
            value={facilityId}
            onChange={(e) => setFacilityId(e.target.value)}
            disabled={!stationCode || loadingFacilities}
            aria-invalid={errors.facility ? true : undefined}
            aria-describedby={errors.facility ? "facility-error" : undefined}
          >
            <option value="">
              {!stationCode ? "Choose a station first" : loadingFacilities ? "Loading…" : "Choose a facility"}
            </option>
            {facilities.map((f) => (
              <option key={f.id} value={f.id}>
                {facilityTitle(f.type)}
                {f.locationText ? ` · ${f.locationText}` : ""}
              </option>
            ))}
          </select>
          {stationCode && !loadingFacilities && facilities.length === 0 && (
            <p className="t-caption t-muted">This station has no elevators or ramps on record to report.</p>
          )}
          {errors.facility && (
            <p id="facility-error" className={styles.error}>
              {errors.facility}
            </p>
          )}
        </div>

        <div className={styles.group}>
          <label htmlFor="note" className="t-label">
            What happened? (optional)
          </label>
          <textarea
            id="note"
            className="field"
            rows={4}
            maxLength={MAX_NOTE}
            value={note}
            onChange={(e) => setNote(e.target.value)}
            aria-invalid={errors.note ? true : undefined}
            aria-describedby={errors.note ? "note-error note-count" : "note-count"}
          />
          <p id="note-count" className="t-caption t-muted">
            {note.length} / {MAX_NOTE}
          </p>
          {errors.note && (
            <p id="note-error" className={styles.error}>
              {errors.note}
            </p>
          )}
        </div>

        <div className={styles.actions}>
          <button type="submit" className="btn btn-primary" disabled={submitting}>
            {submitting ? "Saving…" : "Save report"}
          </button>
          <Link href="/reports" className="btn btn-secondary">
            Cancel
          </Link>
        </div>
      </form>
    </div>
  );
}
