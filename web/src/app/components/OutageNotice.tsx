import { formatAge } from "../lib/format";
import { facilityTitle, issueText } from "../lib/labels";
import type { FacilityDTO, OutageDTO } from "../lib/api/types";
import styles from "./OutageNotice.module.css";

interface Item {
  facility: FacilityDTO;
  outage: OutageDTO;
}

/** Open outage reports at a station. Notes written by travellers are never shown. */
export default function OutageNotice({ items }: { items: Item[] }) {
  if (items.length === 0) return null;

  return (
    <section className={styles.box} aria-labelledby="outage-heading">
      <h2 id="outage-heading" className="t-heading">
        Outage reported
      </h2>
      <ul className={styles.list}>
        {items.map(({ facility, outage }) => {
          const confirmed = outage.label === "Verified";
          return (
            <li key={outage.id} className={styles.item}>
              <p className="t-label">
                {facilityTitle(facility.type)} · {issueText(outage.issue)}
              </p>
              {facility.locationText && <p className="t-body">{facility.locationText}</p>}
              <p className="t-caption">
                {confirmed ? "Operator-confirmed" : "Unconfirmed community report"} · {formatAge(outage.ageHours)}
                {outage.isSample ? " · Sample" : ""}
              </p>
              <p className="t-caption">
                {outage.affectsRouting && confirmed
                  ? "Journeys that start or end here show No suitable step-free route."
                  : "Shown as a caution on journeys. It does not block routes."}
              </p>
            </li>
          );
        })}
      </ul>
    </section>
  );
}
