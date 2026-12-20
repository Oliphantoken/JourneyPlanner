import styles from "./HeroCard.module.css";

export default function HeroCard() {
  return (
    <section className={styles.hero} aria-labelledby="hero-title">
      <p className={styles.chip}>Lagos · Blue Line</p>
      <h1 id="hero-title" className="t-display">
        Better routes. <span className={styles.accent}>Fewer barriers.</span>
      </h1>
      <p className="t-body">
        Find a step-free Lagos Blue Line route, check rider-reported elevator outages, and follow clear directions.
      </p>
    </section>
  );
}
