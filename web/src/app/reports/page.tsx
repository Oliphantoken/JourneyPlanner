import KnowBeforeYouGo from "../components/KnowBeforeYouGo";
import SessionReports from "../components/SessionReports";
import { OUTAGE_STALE_HOURS } from "../lib/labels";

export default function ReportsPage() {
  return (
    <div className="stack">
      <div>
        <p className="eyebrow">Community access</p>
        <h1 className="t-title">Reports</h1>
      </div>
      <p className="t-body t-muted">
        {`Elevator status can come from reports. Unconfirmed reports are marked stale after ${OUTAGE_STALE_HOURS} hours.`}
      </p>
      <SessionReports />
      <KnowBeforeYouGo />
    </div>
  );
}
