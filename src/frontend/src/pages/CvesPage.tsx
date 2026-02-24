import { useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { Card } from "../components/ui/Card";
import { useCves } from "../hooks/usePortalData";

export function CvesPage() {
  const [page, setPage] = useState(1);
  const pageSize = 50;
  const cves = useCves(page, pageSize);
  const totalPages = Math.max(1, Math.ceil((cves.data?.totalCount ?? 0) / pageSize));
  const canNext = page < totalPages;
  const canPrev = page > 1;
  const pageText = useMemo(() => `Page ${page} of ${totalPages}`, [page, totalPages]);

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <h2 className="text-2xl font-semibold">CVE Feed</h2>
        <p className="text-sm text-slate-400">Total: {cves.data?.totalCount ?? 0}</p>
      </div>
      <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
        {cves.data?.items.map((item) => (
          <Card key={item.id} title={item.cveId} subtitle={item.severity ?? "Unknown severity"}>
            <p className="text-sm text-slate-400">CVSS: {item.cvssScore ?? "N/A"}</p>
            <Link to={`/cves/${item.id}`} className="mt-2 inline-block text-sm font-semibold text-cyan-300 hover:text-cyan-200">
              Open details
            </Link>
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
