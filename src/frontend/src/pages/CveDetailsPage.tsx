import { useParams } from "react-router-dom";
import { Card } from "../components/ui/Card";
import { useCve } from "../hooks/usePortalData";

export function CveDetailsPage() {
  const { id = "" } = useParams();
  const cve = useCve(id);

  if (!cve.data) {
    return <p className="text-slate-300">Loading vulnerability...</p>;
  }

  return (
    <div className="space-y-6">
      <Card title={cve.data.cveId} subtitle={cve.data.severity ?? "Unknown severity"}>
        <div className="max-w-4xl">
          <p className="text-sm leading-7 text-slate-300">{cve.data.description ?? "No description available."}</p>
          <p className="mt-3 text-sm text-slate-400">CVSS: {cve.data.cvssScore ?? "N/A"}</p>
          <p className="mt-1 text-sm text-slate-400">Published: {new Date(cve.data.publishedAtUtc).toLocaleString()}</p>
          <p className="mt-1 text-sm text-slate-400">Last Updated: {new Date(cve.data.lastModifiedAtUtc).toLocaleString()}</p>
          <p className="mt-1 text-sm text-slate-400">CVE Program: {cve.data.cveProgram ?? "N/A"}</p>
        </div>
        <a
          href={`https://www.cve.org/CVERecord?id=${encodeURIComponent(cve.data.cveId)}`}
          target="_blank"
          rel="noreferrer"
          className="mt-3 inline-block text-sm text-lime-300 hover:text-lime-200"
        >
          Open in cve.org
        </a>
      </Card>
      <Card title="Product Status" subtitle="Affected products from NVD">
        {cve.data.productStatuses.length === 0 ? (
          <p className="text-sm text-slate-400">No affected product data available.</p>
        ) : (
          <ul className="list-disc space-y-1 pl-5 text-sm text-slate-300">
            {cve.data.productStatuses.map((item) => (
              <li key={item}>{item}</li>
            ))}
          </ul>
        )}
      </Card>
      <Card title="References" subtitle="External advisories and reports">
        {cve.data.references.length === 0 ? (
          <p className="text-sm text-slate-400">No references available.</p>
        ) : (
          <ul className="max-w-4xl space-y-2">
            {cve.data.references.map((reference) => (
              <li key={reference}>
                <a
                  href={reference}
                  target="_blank"
                  rel="noreferrer"
                  className="text-sm text-sky-300 hover:text-sky-200"
                >
                  {reference}
                </a>
              </li>
            ))}
          </ul>
        )}
      </Card>
      <Card title="AI Placeholders" subtitle="Phase 2">
        <p className="text-sm text-slate-400">Summary: {cve.data.aiSummary ?? ""}</p>
        <p className="text-sm text-slate-400">Recommendation: {cve.data.aiRecommendation ?? ""}</p>
        <p className="text-sm text-slate-400">Entities: {cve.data.aiEntities.join(", ")}</p>
      </Card>
    </div>
  );
}
