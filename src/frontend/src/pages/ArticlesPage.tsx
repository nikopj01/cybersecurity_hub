import { useEffect, useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { Thumbnail } from "../components/ui/Thumbnail";
import { useArticles } from "../hooks/usePortalData";

const articleDateFormatter = new Intl.DateTimeFormat("en-US", {
  month: "short",
  day: "numeric",
  year: "numeric",
});

const feedProviderOptions = [
  { value: "", label: "All providers" },
  { value: "CSOOnline", label: "CSO Online" },
  { value: "BleepingComputer", label: "Bleeping Computer" },
  { value: "DarkReading", label: "DarkReading" },
  { value: "TheHackersNews", label: "The Hackers News" },
  { value: "SecurityWeek", label: "SecurityWeek" },
];

export function ArticlesPage() {
  const [page, setPage] = useState(1);
  const [searchInput, setSearchInput] = useState("");
  const [debouncedTitle, setDebouncedTitle] = useState("");
  const [selectedSourceName, setSelectedSourceName] = useState("");
  const pageSize = 30;

  useEffect(() => {
    const timeoutId = window.setTimeout(() => {
      setDebouncedTitle(searchInput.trim());
    }, 300);

    return () => window.clearTimeout(timeoutId);
  }, [searchInput]);

  useEffect(() => {
    setPage(1);
  }, [debouncedTitle, selectedSourceName]);

  const articles = useArticles({
    page,
    pageSize,
    title: debouncedTitle,
    sourceName: selectedSourceName,
  });

  const totalPages = Math.max(1, Math.ceil((articles.data?.totalCount ?? 0) / pageSize));
  const canNext = page < totalPages;
  const canPrev = page > 1;
  const pageText = useMemo(() => `Page ${page} of ${totalPages}`, [page, totalPages]);

  return (
    <div className="space-y-5">
      <header className="rounded-xl border border-slate-800 bg-slate-900/70 p-4 ring-1 ring-inset ring-white/5">
        <div className="flex flex-wrap items-center justify-between gap-2">
          <h2 className="text-2xl font-semibold tracking-tight text-slate-100">Cybersecurity Articles</h2>
          <p className="text-sm text-slate-400">Total: {articles.data?.totalCount ?? 0}</p>
        </div>

        <div className="mt-4 flex flex-col gap-3 lg:flex-row">
          <label htmlFor="article-title-search" className="relative block flex-1">
            <span className="sr-only">Search by article title</span>
            <span className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-slate-500">
              <IconSearch />
            </span>
            <input
              id="article-title-search"
              type="text"
              value={searchInput}
              onChange={(event) => setSearchInput(event.target.value)}
              placeholder="Search by article title..."
              className="w-full rounded-lg border border-slate-700 bg-slate-950 px-10 py-2.5 text-sm text-slate-100 outline-none transition focus:border-lime-400/70 focus:ring-2 focus:ring-lime-400/20 placeholder:text-slate-500"
            />
          </label>

          <label htmlFor="article-source-filter" className="block lg:w-64">
            <span className="sr-only">Filter by feed provider</span>
            <select
              id="article-source-filter"
              value={selectedSourceName}
              onChange={(event) => setSelectedSourceName(event.target.value)}
              className="w-full rounded-lg border border-slate-700 bg-slate-950 px-3 py-2.5 text-sm text-slate-100 outline-none transition focus:border-lime-400/70 focus:ring-2 focus:ring-lime-400/20"
            >
              {feedProviderOptions.map((option) => (
                <option key={option.value || "all-providers"} value={option.value}>
                  {option.label}
                </option>
              ))}
            </select>
          </label>
        </div>
      </header>

      <div className="grid grid-cols-1 gap-4 md:grid-cols-2 xl:grid-cols-3">
        {articles.data?.items.map((item) => (
          <article
            key={item.id}
            className="group flex h-full flex-col rounded-xl border border-slate-800 bg-slate-900/75 p-4 shadow-[0_0_0_rgba(0,0,0,0)] transition duration-200 hover:-translate-y-0.5 hover:border-lime-400/45 hover:shadow-[0_12px_30px_rgba(0,0,0,0.35)]"
          >
            <div className="flex items-start gap-4">
              <Thumbnail
                src={item.thumbnailUrl}
                alt={item.title}
                className="h-20 w-20 shrink-0 rounded-md border border-slate-700/70"
                fallbackLabel="News"
              />

              <div className="min-w-0">
                <p className="text-[11px] font-semibold uppercase tracking-[0.15em] text-slate-500">{item.sourceName}</p>
                <h3 className="clamp-2 mt-2 text-base font-bold leading-snug text-slate-100">{item.title}</h3>
              </div>
            </div>

            <div className="mt-4 flex items-center justify-between gap-3 border-t border-slate-800 pt-3">
              <p className="text-xs text-slate-500">{articleDateFormatter.format(new Date(item.publishedAtUtc))}</p>
              <Link
                to={`/articles/${item.id}`}
                className="text-sm font-semibold text-lime-300 transition hover:text-[#CCFF00]"
              >
                Open details
              </Link>
            </div>
          </article>
        ))}
      </div>

      {articles.data && articles.data.items.length === 0 ? (
        <div className="rounded-xl border border-slate-800 bg-slate-900/70 p-4 text-sm text-slate-400">
          No articles match the selected filters.
        </div>
      ) : null}

      <div className="flex items-center justify-between rounded-xl border border-slate-800 bg-slate-900/70 p-3">
        <p className="text-sm text-slate-400">{pageText}</p>
        <div className="flex gap-2">
          <button
            type="button"
            onClick={() => canPrev && setPage((value) => Math.max(1, value - 1))}
            disabled={!canPrev}
            className="rounded-md border border-slate-700 px-3 py-2 text-sm text-slate-200 transition hover:border-lime-400/40 hover:text-lime-200 disabled:cursor-not-allowed disabled:opacity-40"
          >
            Previous
          </button>
          <button
            type="button"
            onClick={() => canNext && setPage((value) => value + 1)}
            disabled={!canNext}
            className="rounded-md border border-slate-700 px-3 py-2 text-sm text-slate-200 transition hover:border-lime-400/40 hover:text-lime-200 disabled:cursor-not-allowed disabled:opacity-40"
          >
            Next
          </button>
        </div>
      </div>
    </div>
  );
}

function IconSearch() {
  return (
    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" aria-hidden="true">
      <circle cx="11" cy="11" r="6" stroke="currentColor" strokeWidth="1.6" />
      <path d="m16 16 4 4" stroke="currentColor" strokeWidth="1.6" />
    </svg>
  );
}
