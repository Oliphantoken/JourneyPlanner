import styles from "../../components/KnowBeforeYouGo.module.css";

export default function KnowBeforeYouGo() {
  return (
    <aside className={styles.box} aria-label="Know before you go">
      <p className="t-label">Know before you go.</p>
      <p className="t-body">Check with station staff if your journey depends on a lift or ramp.</p>
    </aside>
  );
}
