import { useParams } from "react-router-dom";
import { Card } from "../components/ui/Card";
import { Thumbnail } from "../components/ui/Thumbnail";
import { useArticle } from "../hooks/usePortalData";

export function ArticleDetailsPage() {
  const { id = "" } = useParams();
  const article = useArticle(id);

  if (!article.data) {
    return <p className="text-slate-300">Loading article...</p>;
  }

  return (
    <div className="space-y-6">
      <Card title={article.data.title} subtitle={article.data.sourceName}>
        <div className="mb-4">
          <Thumbnail
            src={article.data.thumbnailUrl}
            alt={article.data.title}
            fit="contain"
            className="h-[280px] w-full rounded-lg bg-slate-900 p-2"
            fallbackLabel="Article"
          />
        </div>
        <div className="max-w-4xl">
          <p className="mb-3 text-sm leading-7 text-slate-300">{article.data.description ?? "No description available."}</p>
          <p className="mb-4 text-xs text-slate-500">{new Date(article.data.publishedAtUtc).toLocaleString()}</p>
        </div>
        <a href={article.data.url} className="text-sky-300 hover:text-sky-200" target="_blank" rel="noreferrer">
          Open original source
        </a>
      </Card>
      <Card title="Regex IoC Extraction" subtitle="IPs and file hashes">
        <ul className="list-disc space-y-1 pl-5 text-sm text-slate-300">
          {article.data.iocs.length === 0 ? <li>No IoCs identified.</li> : article.data.iocs.map((ioc) => <li key={ioc}>{ioc}</li>)}
        </ul>
      </Card>
      <Card title="AI Placeholders" subtitle="Phase 2">
        <p className="text-sm text-slate-400">Summary: {article.data.aiSummary ?? ""}</p>
        <p className="text-sm text-slate-400">Recommendation: {article.data.aiRecommendation ?? ""}</p>
        <p className="text-sm text-slate-400">Entities: {article.data.aiEntities.join(", ")}</p>
      </Card>
    </div>
  );
}
