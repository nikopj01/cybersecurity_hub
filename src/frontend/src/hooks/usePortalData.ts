import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { apiClient } from "../lib/api";
import type {
  AlertItem,
  ArticleDetails,
  ArticleSummary,
  BookmarkItem,
  CveDetails,
  CveSummary,
  PagedResult,
  SearchResult,
  TechStackItem,
} from "../types/portal";

interface UseArticlesParams {
  page: number;
  pageSize: number;
  title?: string;
  sourceName?: string;
}

export function useArticles({ page, pageSize, title, sourceName }: UseArticlesParams) {
  const normalizedTitle = title?.trim() ?? "";
  const normalizedSourceName = sourceName?.trim() ?? "";

  return useQuery({
    queryKey: ["articles", page, pageSize, normalizedTitle, normalizedSourceName],
    queryFn: async () => {
      const queryParams = new URLSearchParams({
        page: page.toString(),
        pageSize: pageSize.toString(),
      });
      if (normalizedTitle.length > 0) {
        queryParams.set("title", normalizedTitle);
      }
      if (normalizedSourceName.length > 0) {
        queryParams.set("sourceName", normalizedSourceName);
      }

      const response = await apiClient.get<PagedResult<ArticleSummary>>(`/api/articles?${queryParams.toString()}`);
      return response.data;
    },
  });
}

export function useArticle(id: string) {
  return useQuery({
    queryKey: ["article", id],
    queryFn: async () => {
      const response = await apiClient.get<ArticleDetails>(`/api/articles/${id}`);
      return response.data;
    },
  });
}

export function useCves(page: number, pageSize: number) {
  return useQuery({
    queryKey: ["cves", page, pageSize],
    queryFn: async () => {
      const response = await apiClient.get<PagedResult<CveSummary>>(
        `/api/cves?page=${page}&pageSize=${pageSize}`
      );
      return response.data;
    },
  });
}

export function useCve(id: string) {
  return useQuery({
    queryKey: ["cve", id],
    queryFn: async () => {
      const response = await apiClient.get<CveDetails>(`/api/cves/${id}`);
      return response.data;
    },
  });
}

export function useTechStacks() {
  return useQuery({
    queryKey: ["tech-stacks"],
    queryFn: async () => {
      const response = await apiClient.get<TechStackItem[]>("/api/tech-stacks");
      return response.data;
    },
  });
}

export function useAddTechStack() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (payload: {
      name: string;
      vendor: string;
      product: string;
      version?: string;
    }) => {
      const response = await apiClient.post<TechStackItem>("/api/tech-stacks", payload);
      return response.data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["tech-stacks"] });
    },
  });
}

export function useDeleteTechStack() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (id: string) => {
      await apiClient.delete(`/api/tech-stacks/${id}`);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["tech-stacks"] });
    },
  });
}

export function useAlerts() {
  return useQuery({
    queryKey: ["alerts"],
    queryFn: async () => {
      const response = await apiClient.get<AlertItem[]>("/api/alerts");
      return response.data;
    },
  });
}

export function useMarkAlertRead() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ id, isRead }: { id: string; isRead: boolean }) => {
      const response = await apiClient.patch<AlertItem>(`/api/alerts/${id}`, { isRead });
      return response.data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["alerts"] });
    },
  });
}

export function useSearch(query: string) {
  return useQuery({
    queryKey: ["search", query],
    enabled: query.trim().length > 0,
    queryFn: async () => {
      const response = await apiClient.get<SearchResult>(
        `/api/search?query=${encodeURIComponent(query)}&take=25`
      );
      return response.data;
    },
  });
}

export function useBookmarks() {
  return useQuery({
    queryKey: ["bookmarks"],
    queryFn: async () => {
      const response = await apiClient.get<BookmarkItem[]>("/api/bookmarks");
      return response.data;
    },
  });
}

export function useAddBookmark() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (payload: { itemType: string; itemId: string }) => {
      const response = await apiClient.post<BookmarkItem>("/api/bookmarks", payload);
      return response.data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["bookmarks"] });
    },
  });
}

export function useDeleteBookmark() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (id: string) => {
      await apiClient.delete(`/api/bookmarks/${id}`);
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["bookmarks"] });
    },
  });
}
