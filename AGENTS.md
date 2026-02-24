## Primary Directive (Initialization & State Management)
- **Initialization**: Before starting ANY task, you MUST read `docs/PRD.md` to understand the product requirements and `docs/plan.md` to establish the current project state.
- **Execution Goal**: Find the next unchecked task `[ ]` in `docs/plan.md` and complete the required code implementation, strictly adhering to the features defined in `docs/PRD.md`.
- **State Update (CRITICAL)**: Immediately after finishing a step, you MUST update `docs/plan.md` by changing the empty checkbox `[ ]` to a checked box `[x]`. You MUST save this updated file before asking the user for the next prompt or moving on to the next task.

## Global Working Agreements
- **Architecture**: Enforce a Strict 3-Layer Architecture (`Controllers` -> `Services` -> `Repositories`). Follow KISS, YAGNI, and SOLID principles. Do not speed up or bypass this process.
- **Available MCP Tools**: Only use the following tools when necessary: `Context7`, `Curl MCP`, `Google Cloud (gcloud) MCP`, `Microsoft learn`, `playwright`, `Docker`.

## Backend Rules (`src/backend/*`)
- **Framework**: .NET 8.
- **Database**: Assume a local PostgreSQL database natively running on the host machine. 
  - **Connection details**: host: `localhost`, Database: `postgres`, port: `5432`, username: `postgres`, password: `postgres`.
  - **NEVER** create a `docker-compose.yml` or container for the database.
  - **ORM**: Use Entity Framework Core Code-First migrations.
  - **Migrations Trigger**: ALWAYS run `dotnet ef database update` after generating new migrations.
- **Security & Validation**:
  - **SQL**: STRICTLY use parameterized queries/EF Core methods. NO string concatenation for SQL.
  - **Auth**: Use ASP.NET Core Identity with stateless JWT Bearer Tokens.
  - **Session**: Implement "Remember Me" via a secure Refresh Token flow stored in the DB (HttpOnly Cookie).
  - **Secrets**: Use `appsettings.json` locally. Use Google Secret Manager via Environment Variables for Cloud deployments.
- **Infrastructure**:
  - **Logging**: Use Serilog writing to Console (structured JSON) for Google Cloud Logging compatibility.
  - **Error Handling**: Use Global Exception Middleware to catch crashes, log secure details, and return generic 500 JSON responses.
  - **CORS**: Implement an empty CORS policy by default, dynamically set via environment variables.
  - **Port**: ALWAYS configure the app to listen on the port provided by the Cloud Run `PORT` environment variable (e.g., `http://0.0.0.0:${PORT}`).
- **Testing & Execution**:
  - **Testing Frameworks**: xUnit, Moq, and FluentAssertions.
  - **Run Command**: Use `dotnet run` for local backend testing.
- **Docker Deployment**:
  - ALWAYS use Multi-Stage Docker builds. 
  - Use Alpine-based or Chiseled images for the final production runtime.

### API Specific (`src/backend/api/`)
- **Code Location**: ALWAYS place backend API code here.
- **Documentation**: Implement Swagger/OpenAPI.
- **Validation**: Use FluentValidation for all incoming requests. NEVER validate inside controllers.
- **Containerization**: Must run on Docker Desktop (prepped for Google Cloud Run).

### Automation Worker Specific (`src/backend/automation/`)
- **Code Location**: ALWAYS place backend scheduler code here.
- **Execution Trigger**: MUST expose an HTTP POST endpoint (e.g., Minimal API) to receive triggers from Google Cloud Scheduler. 
- **NEVER** use a continuous background loop.
- **Containerization**: Must run on Docker Desktop (prepped for Google Cloud Run & Cloud Scheduler).

## Frontend Rules (`src/frontend/`)
- **Code Location**: ALWAYS place React code here.
- **Stack**: React, Tailwind CSS, TypeScript. Dark mode enabled by default.
- **Architecture**: STRICTLY separate UI components from business logic. Extract logic into custom hooks.
- **State & Routing**: Use TanStack React Query (server state), Axios with interceptors (JWT injection/refresh logic), and React Router DOM.
- **Execution**: Use `npm run dev` for local testing.

## CI/CD Rules (`src/.github/workflows/`)
- **File Location**: ALWAYS place YAML files here.
- **CI Trigger**: MUST trigger on PRs to `main`. 
  - **Steps**: Restore dependencies, lint (frontend), and run backend unit tests via xUnit.
- **CD Trigger**: MUST trigger on push/merge to `main`.
  - **Steps**: Build Multi-Stage Docker images, push to Google Artifact Registry, deploy to Google Cloud Run.
- **Auth**: STRICTLY use Google Cloud Workload Identity Federation (OIDC) via `google-github-actions/auth`. NEVER use or request long-lived Service Account JSON keys.
- **Secrets**: Read Workload Identity Provider name and GCP Project ID from GitHub Repository Secrets.