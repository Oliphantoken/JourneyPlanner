import { OUTCOME_TEXT } from "../lib/journey";
import type { StepFreeOutcome } from "../lib/api/types";
import styles from "./OutcomeChip.module.css";

/** What the records support, in words. It never says "accessible". */
export default function OutcomeChip({ outcome }: { outcome: StepFreeOutcome }) {
  return <span className={`${styles.chip} ${styles[outcome]}`}>{OUTCOME_TEXT[outcome]}</span>;
}
