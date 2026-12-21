import Link from "next/link";
import { NAV_TABS } from "./tabs";
import styles from "./NavTabs.module.css";

/** The same tabs without the current-page mark. It shows while the real tabs read the URL. */
export default function NavTabsFallback() {
  return (
    <nav aria-label="Main">
      <ul className={styles.list}>
        {NAV_TABS.map((tab) => (
          <li key={tab.href} className={styles.item}>
            <Link href={tab.href} className={styles.tab}>
              {tab.label}
            </Link>
          </li>
        ))}
      </ul>
    </nav>
  );
}
