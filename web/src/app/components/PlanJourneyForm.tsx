import type { StationListItemDTO } from "../lib/api/types";
import styles from "./PlanJourneyForm.module.css";

interface Props {
  stations: StationListItemDTO[];
  from?: string;
  to?: string;
  stepFree: boolean;
}

/** A plain HTML form that opens the results page. It works without JavaScript. */
export default function PlanJourneyForm({ stations, from, to, stepFree }: Props) {
  return (
    <form action="/journey" method="get" className="card" aria-labelledby="plan-heading">
      <h2 id="plan-heading" className="t-heading">
        Plan a journey
      </h2>

      <div className={styles.group}>
        <label htmlFor="from" className="t-label">
          Starting station
        </label>
        <select id="from" name="from" required defaultValue={from ?? ""} className="field">
          <option value="" disabled>
            Choose a station
          </option>
          {stations.map((s) => (
            <option key={s.code} value={s.code}>
              {s.name}
            </option>
          ))}
        </select>
      </div>

      <div className={styles.group}>
        <label htmlFor="to" className="t-label">
          Destination
        </label>
        <select id="to" name="to" required defaultValue={to ?? ""} className="field">
          <option value="" disabled>
            Choose a station
          </option>
          {stations.map((s) => (
            <option key={s.code} value={s.code}>
              {s.name}
            </option>
          ))}
        </select>
      </div>

      <label className={styles.check} htmlFor="stepFree">
        <input id="stepFree" name="stepFree" type="checkbox" value="true" defaultChecked={stepFree} />
        <span>
          <span className="t-label">Prefer step-free access</span>
          <span className={`${styles.hint} t-caption t-muted`}>Highlight lifts, ramps and access gaps.</span>
        </span>
      </label>

      <button type="submit" className="btn btn-primary">
        Search routes →
      </button>
    </form>
  );
}
