import { useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { Card } from "../components/ui/Card";
import { Thumbnail } from "../components/ui/Thumbnail";
import { useArticles } from "../hooks/usePortalData";

export function ArticlesPage() {
  const [page, setPage] = useState(1);
  const pageSize = 30;
  const articles = useArticles(page, pageSize);
  const totalPages = Math.max(1, Math.ceil((articles.data?.totalCount ?? 0) / pageSize));
  const canNext = page < totalPages;
  const canPrev = page > 1;
  const pageText = useMemo(() => `Page ${page} of ${totalPages}`, [page, totalPages]);

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <h2 className="text-2xl font-semibold text-slate-100">Cybersecurity Articles</h2>
        <p className="text-sm text-slate-400">Total: {articles.data?.totalCount ?? 0}</p>
      </div>
      <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
        {articles.data?.items.map((item) => (
          <Card key={item.id} title={item.title} subtitle={item.sourceName}>
            <div className="flex items-start gap-4">
              <Thumbnail src={item.thumbnailUrl} alt={item.title} className="h-20 w-20 shrink-0 rounded-md" fallbackLabel="News" />
              <div className="min-w-0 space-y-2">
                <p className="clamp-2 text-sm text-slate-300">{item.title}</p>
                <p className="text-xs text-slate-400">{new Date(item.publishedAtUtc).toLocaleString()}</p>
                <Link to={`/articles/${item.id}`} className="text-sm font-semibold text-lime-300 hover:text-lime-200">
                  Open details
                </Link>
              </div>
            </div>
          </Card>
        ))}
      </div>
      <div className="flex items-center justify-between rounded-xl border border-white/10 bg-slate-950 p-3">
        <p className="text-sm text-slate-400">{pageText}</p>
        <div className="flex gap-2">
          <button
            type="button"
            onClick={() => canPrev && setPage((value) => Math.max(1, value - 1))}
            disabled={!canPrev}
            className="rounded-md border border-white/10 px-3 py-2 text-sm text-slate-200 disabled:cursor-not-allowed disabled:opacity-40"
          >
            Previous
          </button>
          <button
            type="button"
            onClick={() => canNext && setPage((value) => value + 1)}
            disabled={!canNext}
            className="rounded-md border border-white/10 px-3 py-2 text-sm text-slate-200 disabled:cursor-not-allowed disabled:opacity-40"
          >
            Next
          </button>
        </div>
      </div>
    </div>
  );
}
