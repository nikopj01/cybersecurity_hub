export interface AuthResponse {
  accessToken: string;
  expiresAtUtc: string;
  email: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}

export interface ArticleSummary {
  id: string;
  sourceName: string;
  title: string;
  url: string;
  publishedAtUtc: string;
  thumbnailUrl?: string;
}

export interface ArticleDetails extends ArticleSummary {
  description?: string;
  iocs: string[];
  aiSummary?: string;
  aiRecommendation?: string;
  aiEntities: string[];
}

export interface CveSummary {
  id: string;
  cveId: string;
  cvssScore?: number;
  severity?: string;
  publishedAtUtc: string;
}

export interface CveDetails extends CveSummary {
  description?: string;
  lastModifiedAtUtc: string;
  cveProgram?: string;
  productStatuses: string[];
  references: string[];
  aiSummary?: string;
  aiRecommendation?: string;
  aiEntities: string[];
}

export interface TechStackItem {
  id: string;
  name: string;
  vendor: string;
  product: string;
  version?: string;
}

export interface AlertItem {
  id: string;
  cveId: string;
  message: string;
  severity?: string;
  isRead: boolean;
  createdAtUtc: string;
}

export interface BookmarkItem {
  id: string;
  itemType: string;
  itemId: string;
  createdAtUtc: string;
}

export interface SearchItem {
  itemType: string;
  itemId: string;
  title: string;
  description?: string;
}

export interface SearchResult {
  items: SearchItem[];
}
