import { useState } from "react";
import { useEffect } from "react";
import { useSearchParams } from "react-router-dom";
import { Button } from "../components/ui/Button";
import { Card } from "../components/ui/Card";
import {
  useAddBookmark,
  useBookmarks,
  useDeleteBookmark,
  useSearch,
} from "../hooks/usePortalData";

export function SearchBookmarksPage() {
  const [searchParams] = useSearchParams();
  const [query, setQuery] = useState("");
  const initialQuery = searchParams.get("query") ?? "";
  useEffect(() => {
    if (initialQuery.trim().length > 0) {
      setQuery(initialQuery);
    }
  }, [initialQuery]);
  const search = useSearch(query);
  const bookmarks = useBookmarks();
  const addBookmark = useAddBookmark();
  const deleteBookmark = useDeleteBookmark();

  return (
    <div className="space-y-6">
      <Card title="Search & Investigation Workspace" subtitle="Find historical CVEs/articles, then save important leads as bookmarks">
        <p className="max-w-3xl text-sm text-slate-300">
          Use this page during investigations when you need to pivot across prior intelligence quickly. Search by CVE
          ID, product name, malware family, or source topic and bookmark records you need to track.
        </p>
      </Card>
      <div className="grid grid-cols-1 gap-6 lg:grid-cols-2">
      <Card title="Search Intelligence" subtitle="Articles + CVEs">
        <input
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          className="mb-4 w-full rounded-md border border-slate-700 bg-slate-950 px-3 py-2"
          placeholder="Search terms..."
        />
        <ul className="space-y-3">
          {search.data?.items.map((item) => (
            <li key={`${item.itemType}-${item.itemId}`} className="rounded-md border border-slate-700 p-3">
              <p className="font-medium">{item.title}</p>
              <p className="text-xs uppercase tracking-wide text-slate-400">{item.itemType}</p>
              <Button
                className="mt-2"
                variant="secondary"
                onClick={() => addBookmark.mutate({ itemType: item.itemType, itemId: item.itemId })}
              >
                Bookmark
              </Button>
            </li>
          ))}
          {query.trim().length > 0 && (search.data?.items.length ?? 0) === 0 ? (
            <li className="rounded-md border border-slate-700 p-3 text-sm text-slate-400">No matching records found.</li>
          ) : null}
        </ul>
      </Card>
      <Card title="Bookmarks" subtitle="Saved investigation artifacts">
        <ul className="space-y-3">
          {bookmarks.data?.map((bookmark) => (
            <li key={bookmark.id} className="flex items-center justify-between rounded-md border border-slate-700 p-3">
              <p className="text-sm">
                {bookmark.itemType} - {bookmark.itemId}
              </p>
              <Button variant="danger" onClick={() => deleteBookmark.mutate(bookmark.id)}>
                Remove
              </Button>
            </li>
          ))}
        </ul>
      </Card>
      </div>
    </div>
  );
}
