import Link from "next/link";
import styles from "./StationLine.module.css";

/** Stations in order along a line, each linking to its station page. */
export default function StationLine({ items }: { items: { code: string; name: string }[] }) {
  return (
    <ol className={styles.list}>
      {items.map((s) => (
        <li key={s.code} className={styles.item}>
          <Link href={`/stations/${s.code}`} className={styles.link}>
            <span>{s.name}</span>
            <span aria-hidden="true">›</span>
          </Link>
        </li>
      ))}
    </ol>
  );
}
