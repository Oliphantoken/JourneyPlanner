import type { StopRef } from "../lib/api/types";
import styles from "./RouteMap.module.css";

interface Props {
  stops: StopRef[];
  /** Station codes with an outage confirmed by an official page or a site visit. */
  blockedCodes: string[];
}

/** A simple schematic of the stations on the route. The full station list is in the route details. */
export default function RouteMap({ stops, blockedCodes }: Props) {
  const left = 28;
  const right = 292;
  const y = 36;
  const gap = stops.length > 1 ? (right - left) / (stops.length - 1) : 0;
  const points = stops.map((s, i) => ({ ...s, x: left + gap * i }));
  const blocked = points.filter((p) => blockedCodes.includes(p.code));

  const description =
    `Route diagram with ${stops.length} stations in order: ${stops.map((s) => s.name).join(", ")}.` +
    (blocked.length > 0 ? ` Confirmed elevator outage at ${blocked.map((b) => b.name).join(", ")}.` : "");

  return (
    <figure className={styles.figure}>
      <svg viewBox="0 0 320 76" role="img" aria-label={description} className={styles.svg}>
        <line x1={left} x2={right} y1={y} y2={y} className={styles.line} />
        {points.map((p, i) => {
          const isEnd = i === 0 || i === points.length - 1;
          return <circle key={p.code} cx={p.x} cy={y} r={isEnd ? 8 : 6} className={isEnd ? styles.end : styles.dot} />;
        })}
        {blocked.map((p) => (
          <g key={`x-${p.code}`} className={styles.x}>
            <line x1={p.x - 6} x2={p.x + 6} y1={y - 22} y2={y - 10} />
            <line x1={p.x + 6} x2={p.x - 6} y1={y - 22} y2={y - 10} />
          </g>
        ))}
        {points.length > 0 && (
          <>
            <text x={left - 8} y={68} textAnchor="start" className={styles.label}>
              {points[0].name}
            </text>
            <text x={right + 8} y={68} textAnchor="end" className={styles.label}>
              {points[points.length - 1].name}
            </text>
          </>
        )}
      </svg>
      <figcaption className="t-caption t-muted">
        Schematic of the stations on this route, not to scale. A cross marks a station with a confirmed elevator outage.
      </figcaption>
    </figure>
  );
}
