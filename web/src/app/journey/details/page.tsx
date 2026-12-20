import Link from "next/link";
import KnowBeforeYouGo from "@/app/components/KnowBeforeYouGo";

export default function RouteDetailsPage() {
  return (
    <div className="stack">
      <Link href="/" className="t-label">
        ‹ Plan another journey
      </Link>
      <div>
        <p className="eyebrow">Plan journey</p>
        <h1 className="t-title">Route details</h1>
      </div>
      <p className="t-body t-muted">The directions screen arrives in Step 21.</p>
      <KnowBeforeYouGo />
    </div>
  );
}
