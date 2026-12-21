import type { Metadata, Viewport } from "next";
import { Suspense } from "react";
import "./globals.css";
import NavTabs from "./components/NavTabs";
import NavTabsFallback from "./components/NavTabsFallback";

export const metadata: Metadata = {
  title: "OpenRoute · Lagos Blue Line accessibility",
  description:
    "Find a Lagos Blue Line journey, see what station records say about step-free access, and report elevator problems.",
};

export const viewport: Viewport = {
  width: "device-width",
  initialScale: 1,
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="en">
      <body>
        <a className="skip-link" href="#main">
          Skip to main content
        </a>
        <header style={{ background: "var(--surface)", borderBottom: "1px solid var(--border)" }}>
          <div className="page" style={{ paddingTop: 16, paddingBottom: 12 }}>
            <p className="t-heading" style={{ marginBottom: 12 }}>
              OpenRoute
            </p>
            <Suspense fallback={<NavTabsFallback />}>
              <NavTabs />
            </Suspense>
          </div>
        </header>
        <main id="main" className="page" style={{ paddingTop: 24, paddingBottom: 32 }}>
          {children}
        </main>
        <footer className="page t-caption t-muted" style={{ paddingBottom: 32 }}>
          OpenRoute · Lagos Blue Line accessibility
        </footer>
      </body>
    </html>
  );
}
