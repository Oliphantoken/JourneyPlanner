import Image from "next/image";
import Link from "next/link";
import styles from "./Brand.module.css";

/** The logo and name, linking to the home page. The image is decorative because the name sits beside it. */
export default function Brand() {
  return (
    <Link href="/" className={styles.brand}>
      <Image src="/logo.png" alt="" width={36} height={36} priority />
      <span className="t-heading">OpenRoute</span>
    </Link>
  );
}
