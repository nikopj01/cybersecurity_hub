import { Link } from "react-router-dom";

const features = [
  {
    title: "Threat Intelligence Feed",
    description: "Aggregates cybersecurity news and vulnerability signals into one analyst-friendly workspace.",
  },
  {
    title: "CVE Investigation",
    description: "Tracks CVEs with severity, score, references, and affected product context for fast triage.",
  },
  {
    title: "Tech Stack Mapping",
    description: "Filters vulnerability noise by matching findings against your actual products and versions.",
  },
  {
    title: "Alerting & Search",
    description: "Notifies on relevant exposure and supports investigation with search and bookmarking workflows.",
  },
];

export function LandingPage() {
  return (
    <main className="min-h-screen bg-[radial-gradient(circle_at_75%_0%,#dcf97f40_0%,transparent_45%),radial-gradient(circle_at_15%_0%,#7dd3fc2b_0%,transparent_35%),linear-gradient(180deg,#06080d_0%,#020409_65%,#020409_100%)] text-zinc-100">
      <header className="border-b border-lime-300/10 bg-black/55 backdrop-blur-xl">
        <div className="mx-auto flex max-w-7xl items-center justify-between px-5 py-4">
          <p className="text-sm font-semibold uppercase tracking-[0.2em] text-lime-200">Cybersecurity Portal</p>
          <div className="flex items-center gap-2">
            <Link
              to="/login"
              className="rounded-lg border border-zinc-600 bg-zinc-900/80 px-4 py-2 text-sm text-zinc-200 transition hover:bg-zinc-800"
            >
              Login
            </Link>
            <Link
              to="/register"
              className="rounded-lg border border-lime-300/60 bg-lime-300 px-4 py-2 text-sm font-medium text-zinc-950 transition hover:bg-lime-200"
            >
              Register
            </Link>
          </div>
        </div>
      </header>

      <section className="mx-auto grid max-w-7xl gap-8 px-5 py-14 lg:grid-cols-[1.2fr_1fr]">
        <div className="rounded-2xl border border-zinc-700 bg-[linear-gradient(115deg,rgba(24,24,27,0.94)_0%,rgba(39,39,42,0.9)_40%,rgba(132,204,22,0.22)_100%)] p-8">
          <p className="text-xs uppercase tracking-[0.22em] text-zinc-300">What It Is</p>
          <h1 className="mt-3 text-4xl font-semibold text-zinc-50 md:text-5xl">Modern Cybersecurity Intelligence Portal</h1>
          <p className="mt-4 max-w-3xl text-sm leading-6 text-zinc-300">
            This system centralizes public threat intelligence from cybersecurity RSS feeds and NVD CVE data. It helps
            security teams monitor relevant risks, investigate vulnerabilities, and prioritize response actions from a
            single operational dashboard.
          </p>
          <div className="mt-7 flex flex-wrap gap-3">
            <Link
              to="/login"
              className="rounded-lg border border-lime-300/60 bg-lime-300 px-5 py-2 text-sm font-medium text-zinc-950 transition hover:bg-lime-200"
            >
              Enter Portal
            </Link>
            <Link
              to="/register"
              className="rounded-lg border border-zinc-600 bg-zinc-900/70 px-5 py-2 text-sm text-zinc-200 transition hover:bg-zinc-800"
            >
              Create Account
            </Link>
          </div>
        </div>
        <div className="rounded-2xl border border-zinc-700 bg-zinc-900/70 p-8">
          <p className="text-xs uppercase tracking-[0.22em] text-zinc-400">About Us</p>
          <p className="mt-3 text-sm leading-6 text-zinc-300">
            We build practical cyber operations tools focused on visibility, triage speed, and investigation clarity.
            The platform is designed for analysts and security teams who need reliable intelligence without dashboard
            clutter.
          </p>
          <p className="mt-5 text-sm leading-6 text-zinc-300">
            Our approach combines automation-first ingestion, strict data deduplication, and structured threat views to
            support daily security decision-making.
          </p>
        </div>
      </section>

      <section className="mx-auto max-w-7xl px-5 pb-16">
        <div className="mb-5 flex items-center justify-between">
          <h2 className="text-2xl font-semibold text-zinc-100">Core Features</h2>
          <p className="text-xs uppercase tracking-[0.2em] text-zinc-400">Built For Security Teams</p>
        </div>
        <div className="grid gap-4 md:grid-cols-2">
          {features.map((feature) => (
            <article key={feature.title} className="rounded-xl border border-zinc-700 bg-zinc-900/80 p-5">
              <h3 className="text-lg font-semibold text-zinc-100">{feature.title}</h3>
              <p className="mt-2 text-sm leading-6 text-zinc-300">{feature.description}</p>
            </article>
          ))}
        </div>
      </section>
    </main>
  );
}
