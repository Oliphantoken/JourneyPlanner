"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { NAV_TABS } from "./tabs";
import styles from "./NavTabs.module.css";

/** The main tabs, with the current page marked. It reads the URL, so it must sit inside <Suspense>. */
export default function NavTabs() {
  const pathname = usePathname();

  return (
    <nav aria-label="Main">
      <ul className={styles.list}>
        {NAV_TABS.map((tab) => {
          const active = tab.href === "/" ? pathname === "/" : pathname.startsWith(tab.href);
          return (
            <li key={tab.href} className={styles.item}>
              <Link
                href={tab.href}
                className={active ? `${styles.tab} ${styles.active}` : styles.tab}
                aria-current={active ? "page" : undefined}
              >
                {tab.label}
              </Link>
            </li>
          );
        })}
      </ul>
    </nav>
  );
}
