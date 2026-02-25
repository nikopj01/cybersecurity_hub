import { Link } from "react-router-dom";
import { Thumbnail } from "../components/ui/Thumbnail";
import { useArticles, useCves } from "../hooks/usePortalData";

function StatPanel({
  title,
  value,
  label,
}: {
  title: string;
  value: string;
  label: string;
}) {
  return (
    <section className="relative overflow-hidden rounded-xl border border-zinc-700 bg-zinc-900/80 p-4 shadow-[0_0_30px_rgba(0,0,0,0.35)]">
      <div className="absolute -right-8 -top-8 h-16 w-16 rounded-full bg-lime-200/10 blur-2xl" />
      <p className="text-xs uppercase tracking-[0.14em] text-slate-400">{title}</p>
      <p className="mt-2 text-5xl font-extrabold leading-none text-slate-100">{value}</p>
      <p className="mt-2 text-xs uppercase tracking-[0.18em] text-slate-500">{label}</p>
    </section>
  );
}

export function DashboardPage() {
  const articles = useArticles({ page: 1, pageSize: 10 });
  const cves = useCves(1, 10);
  const articleCount = articles.data?.totalCount ?? 0;
  const cveCount = cves.data?.totalCount ?? 0;
  const criticalCount = cves.data?.items.filter((item) => item.severity?.toLowerCase() === "critical").length ?? 0;
  const criticalRate = cveCount > 0 ? Math.round((criticalCount / cveCount) * 100) : 0;

  return (
    <>
      <section className="relative overflow-hidden rounded-xl border border-white/10 bg-slate-950 p-5 ring-1 ring-inset ring-white/5">
        <div className="absolute -right-8 top-0 h-24 w-24 rounded-full bg-lime-200/10 blur-3xl" />
        <p className="text-xs uppercase tracking-[0.2em] text-slate-400">Threat Operations</p>
        <h2 className="mt-1 text-2xl font-semibold text-slate-100">Dashboard Overview</h2>
        <p className="mt-2 max-w-3xl text-sm text-slate-300">
          Command your cyber intelligence streams from a single control surface. Track published exploits, monitor
          vulnerability velocity, and jump directly into investigations.
        </p>
        <div className="mt-4 flex flex-wrap gap-3">
          <Link
            to="/articles"
            className="rounded-lg border border-lime-300/40 bg-lime-300/10 px-4 py-2 text-sm font-medium text-lime-200 transition hover:bg-lime-300/20"
          >
            Cybersecurity Articles
          </Link>
          <Link
            to="/cves"
            className="rounded-lg border border-zinc-500 bg-zinc-900/55 px-4 py-2 text-sm font-medium text-zinc-200 transition hover:bg-zinc-800/70"
          >
            CVE Intel Feed
          </Link>
        </div>
      </section>
      <section className="grid grid-cols-1 gap-4 md:grid-cols-2 xl:grid-cols-4">
        <StatPanel title="Processed Items" value={articleCount.toLocaleString()} label="Articles Ingested" />
        <StatPanel title="Known CVEs" value={cveCount.toLocaleString()} label="Coverage 2026+" />
        <StatPanel title="Critical CVEs" value={criticalCount.toString()} label="Immediate Priority" />
        <StatPanel title="Critical Rate" value={`${criticalRate}%`} label="Critical / Total CVEs" />
      </section>
      <section className="grid grid-cols-1 gap-4 xl:grid-cols-[1.1fr_1fr_1fr]">
        <div className="rounded-xl border border-white/10 bg-slate-950 p-4 ring-1 ring-inset ring-white/5">
          <header className="mb-4 flex items-center justify-between">
            <div>
              <h3 className="text-lg font-semibold text-slate-100">Cybersecurity Newsfeed</h3>
              <p className="text-xs text-slate-400">Latest ingested articles</p>
            </div>
            <Link to="/articles" className="text-xs text-lime-300 hover:text-lime-200">
              View all
            </Link>
          </header>
          <ul className="space-y-3">
            {articles.data?.items.map((item) => (
              <li key={item.id} className="rounded-lg border border-white/10 bg-slate-900/70 p-3">
                <div className="flex items-start gap-3">
                  <Thumbnail src={item.thumbnailUrl} alt={item.title} className="h-20 w-20 shrink-0 rounded-md" fallbackLabel="News" />
                  <div className="min-w-0">
                    <Link to={`/articles/${item.id}`} className="clamp-2 font-medium text-slate-100 hover:text-lime-200">
                      {item.title}
                    </Link>
                    <p className="mt-1 text-xs text-slate-400">{item.sourceName}</p>
                    <p className="text-xs text-slate-500">{new Date(item.publishedAtUtc).toLocaleString()}</p>
                  </div>
                </div>
              </li>
            ))}
          </ul>
        </div>
        <div className="rounded-xl border border-white/10 bg-slate-950 p-4 ring-1 ring-inset ring-white/5">
          <header className="mb-4 flex items-center justify-between">
            <div>
              <h3 className="text-lg font-semibold text-slate-100">Vulnerability Feed</h3>
              <p className="text-xs text-slate-400">Latest published CVEs</p>
            </div>
            <Link to="/cves" className="text-xs text-lime-300 hover:text-lime-200">
              View all
            </Link>
          </header>
          <ul className="space-y-3">
            {cves.data?.items.map((item) => (
              <li key={item.id} className="rounded-lg border border-white/10 bg-slate-900/70 p-3">
                <Link to={`/cves/${item.id}`} className="clamp-1 font-medium text-slate-100 hover:text-lime-200">
                  {item.cveId}
                </Link>
                <p className="mt-1 text-xs text-slate-400">{item.severity ?? "Unknown severity"}</p>
              </li>
            ))}
          </ul>
        </div>
        <div className="rounded-xl border border-white/10 bg-slate-950 p-4 ring-1 ring-inset ring-white/5">
          <header>
            <p className="text-xs uppercase tracking-[0.2em] text-slate-400">AI Assistant</p>
            <h3 className="mt-1 text-lg font-semibold text-slate-100">Rapid Triage Console</h3>
          </header>
          <div className="mt-4 space-y-3">
            <div className="rounded-lg border border-white/10 bg-slate-900 p-3 text-sm text-slate-200">
              Detect unusual CVE clusters around your current tech stack and prioritize patch actions.
            </div>
            <div className="rounded-lg border border-lime-300/40 bg-lime-300/10 p-3 text-sm text-lime-100 shadow-[0_0_18px_rgba(132,204,22,0.25)]">
              Suggested action: inspect CVEs with severity Critical and exploit maturity indicators first.
            </div>
            <Link
              to="/search-bookmarks"
              className="block rounded-lg border border-white/10 bg-slate-900 px-3 py-2 text-center text-sm font-medium text-slate-200 transition hover:border-lime-300/40 hover:text-lime-100"
            >
              Open Investigation Workspace
            </Link>
          </div>
        </div>
      </section>
    </>
  );
}
