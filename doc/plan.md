# Execution Plan: Cybersecurity Intelligence Portal

## Phase 1: Project Initialization & Infrastructure
- [x] Initialize `src/backend/api/` as a .NET 8 Web API project.
- [x] Initialize `src/backend/automation/` as a .NET 8 Minimal API project.
- [x] Initialize `src/frontend/` with React, TypeScript, and Tailwind CSS.
- [x] Create `Dockerfile` (Multi-stage, Alpine/Chiseled) for `src/backend/api/`.
- [x] Create `Dockerfile` (Multi-stage, Alpine/Chiseled) for `src/backend/automation/`.

## Phase 2: Database & Security Setup
- [x] Configure `appsettings.json` for local PostgreSQL connection (`localhost:5432`).
- [x] Install EF Core packages and configure the DbContext.
- [x] Implement ASP.NET Core Identity models and initial migration.
- [x] Generate database schema via `dotnet ef database update`.
- [x] Implement JWT Bearer Token generation and validation logic in `src/backend/api/`.
- [x] Implement HttpOnly Cookie Refresh Token flow ("Remember Me") in `src/backend/api/`.

## Phase 3: Automation Worker (Data Ingestion)
- [x] Configure `src/backend/automation/` to expose an HTTP POST endpoint for Google Cloud Scheduler triggers.
- [x] Create HTTP clients to pull NVD API data.
- [x] Create XML/RSS parsers for TheHackersNews, BleepingComputer, DarkReading, CSOOnline, and SecurityWeek.
- [x] Implement deduplication logic (CVE-ID for NVD, URL/RSS GUID for newsfeeds) before DB insertion.
- [x] Implement Regex IoC Extraction logic (IPs, file hashes) during the ingestion pipeline.
- [x] Configure Serilog for structured JSON logging.

## Phase 4: Core API Development (3-Layer Architecture)
- [x] Implement Repositories for Articles, CVEs, Users, and Tech Stacks.
- [x] Implement Services for business logic (Filtering, Bookmarking, Searching).
- [x] Implement Controllers with FluentValidation for all incoming requests.
- [x] Create endpoints for fetching paginated Articles and Article details.
- [x] Create endpoints for fetching paginated CVEs and CVE details.
- [x] Create endpoints for user Tech Stack management.
- [x] Create endpoints for In-App Alert Inbox retrieval and management.
- [x] Create endpoints for Search and Bookmarking.
- [x] Implement Global Exception Middleware for structured error handling.
- [x] Configure Swagger/OpenAPI documentation.

## Phase 5: Frontend UI Development
- [x] Configure TanStack React Query and Axios interceptors (JWT injection/refresh).
- [x] Configure React Router DOM.
- [x] Develop shared UI components (Cards, Modals, Buttons) with Tailwind CSS (Dark mode).
- [x] Build Authentication views (Login, Register).
- [x] Build Dashboard view (Newsfeed list, CVE list).
- [x] Build Article Details view (with Regex IoC list and empty AI placeholders).
- [x] Build CVE Details view (with empty AI placeholders).
- [x] Build Tech Stack Configuration view.
- [x] Build In-App Alert Inbox view.
- [x] Build Search & Bookmark views.

## Phase 6: CI/CD & Testing
- [x] Write xUnit tests for core backend services and FluentAssertions.
- [x] Create `src/.github/workflows/ci.yml` (trigger on PR to `main`: lint, restore, xUnit tests).
- [x] Create `src/.github/workflows/cd.yml` (trigger on merge to `main`: multi-stage Docker build, push to Artifact Registry, deploy to Cloud Run).
- [x] Configure GitHub Repository Secrets for Workload Identity Federation.

## Phase 7: Cost-First AI Enrichment
- [x] Implement Vertex AI article enrichment with daily budget cap and fail-open ingestion behavior in `src/backend/automation/`.
