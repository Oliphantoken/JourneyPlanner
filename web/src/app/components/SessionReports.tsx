"use client";

import Link from "next/link";
import { useMemo, useSyncExternalStore } from "react";
import { formatDateTime } from "../lib/format";
import { facilityTitle, issueText } from "../lib/labels";
import {
  getSessionReportsServerSnapshot,
  getSessionReportsSnapshot,
  parseSessionReports,
  subscribeSessionReports,
} from "../lib/sessionReports";
import styles from "./SessionReports.module.css";

/** Reports the traveller saved during this browser session. */
export default function SessionReports() {
  const raw = useSyncExternalStore(
    subscribeSessionReports,
    getSessionReportsSnapshot,
    getSessionReportsServerSnapshot,
  );
  const reports = useMemo(() => parseSessionReports(raw), [raw]);

  return (
    <section className="card stack" aria-labelledby="session-heading">
      <h2 id="session-heading" className="t-heading">
        Session reports
      </h2>

      {reports.length === 0 ? (
        <div className={styles.empty}>
          <p className="t-label">No new reports from you</p>
          <p className="t-body t-muted">{"A missing report doesn't mean an elevator is working."}</p>
        </div>
      ) : (
        <ul className={styles.list}>
          {reports.map((r) => (
            <li key={r.id} className={styles.item}>
              <p className="t-label">
                {r.stationName} · {facilityTitle(r.facilityType)}
              </p>
              <p className="t-caption t-muted">
                {r.label} · Unconfirmed community report · {issueText(r.issue)} · {formatDateTime(r.reportedAtUtc)}
              </p>
              {r.locationText && <p className="t-caption t-muted">{r.locationText}</p>}
              {r.note && <p className="t-body">{r.note}</p>}
            </li>
          ))}
        </ul>
      )}

      <Link href="/reports/new" className="btn btn-primary">
        Report an issue →
      </Link>
      <Link href="/" className="btn btn-secondary">
        Plan a journey →
      </Link>
    </section>
  );
}
