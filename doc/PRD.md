# Product Requirements Document (PRD): Cybersecurity Intelligence Portal

## 1. Project Overview
The project is a cybersecurity portal. 
The full system requires a UI, an API, and an Automation Worker. 
The UI and API are mostly to retrieve the stored data. 
This stored data is coming from the Automation Worker that constantly pulls data from the vulnerability and cybersecurity newsfeed data sources. 
Ensure the stored data is not duplicated. 
Use the CVE-ID as the unique identifier for vulnerabilities and the article URL or RSS GUID for newsfeeds.

## 2. Technical Architecture & Constraints
* **Architecture Pattern**: Strict 3-Layer Architecture (Controllers -> Services -> Repositories) enforcing KISS, YAGNI, and SOLID principles.
* **Backend (`src/backend/*`)**: .NET 8, EF Core Code-First (PostgreSQL local host running natively), Serilog for structured JSON logging, and Global Exception Middleware. 
* **Security & Auth**: ASP.NET Core Identity with stateless JWT Bearer Tokens and a secure HttpOnly Cookie Refresh Token flow.
* **Frontend (`src/frontend/`)**: React, Tailwind CSS, TypeScript, TanStack React Query, Axios, and React Router DOM. Dark mode enabled by default.
* **CI/CD**: GitHub Actions deploying to Google Cloud Run and Google Artifact Registry via Workload Identity Federation. 

## 3. Core Features (Phase 1)
**Newsfeed Aggregation**: Show a list of cybersecurity articles from the list of newsfeeds. [cite_start]Allow users to click the article and view details like title, thumbnail, description, date, etc.. [cite_start]Add an empty placeholder for AI summarization, recommendation, and entity extraction. [cite_start]For now, let it be empty.
**Vulnerability Tracking**: Show a list of vulnerabilities such as CVEs. [cite_start]Allow users to click the CVE and view more details based on retrieved information. [cite_start]Add an empty placeholder for AI summarization, recommendation, and entity extraction. [cite_start]For now, let it be empty.
**Tech Stack Filtering**: Users can define their specific hardware and software environment to automatically filter out noise and only see vulnerabilities that directly affect their infrastructure.
**In-App Alert Inbox**: A dedicated notification center within the portal alerts users the moment a newly published vulnerability matches their tech stack and exceeds their defined severity threshold.
**Advanced Search & Bookmarking**: A robust internal search engine allows analysts to quickly query historical CVEs and news articles. [cite_start]Users have the ability to bookmark items for ongoing threat investigations.
**Regex IoC Extraction**: The background worker uses standard regular expressions to scan news articles and automatically list basic indicators (like IP addresses and file hashes) at the bottom of the article view.

## 4. AI Features (Phase 2)
**Rollout Strategy**: Plan to add AI features but let it be the last stage of the project. [cite_start]Build the project without AI features unless specified.
**Automated Role-Based Summarization**: Background AI automatically generates executive and technical summaries of threat reports upon ingestion. [cite_start]This allows users to consume the insights without any prompt interface.
**Contextual Entity Extraction**: The backend AI safely parses incoming articles to identify threat actors, malware, and malicious infrastructure. [cite_start]These are displayed as clickable, static tags within the UI.
**Automated Localization**: The system automatically translates complex English intelligence into accurate Japanese during the background ingestion phase. [cite_start]It serves localized content natively to the end-user.
**Semantic Recommendation Engine**: The backend uses AI vector embeddings instead of a vulnerable chatbot. [cite_start]It automatically surfaces highly related historical CVEs and articles based on the specific threat the user is currently viewing.

## 5. External Data Sources
**Vulnerabilities**: Data source for vulnerability is the NVD API (https://nvd.nist.gov/developers/vulnerabilities).
**Newsfeeds**: Data source for cybersecurity newsfeeds include TheHackersNews, BleepingComputer, DarkReading, CSOOnline, and SecurityWeek.