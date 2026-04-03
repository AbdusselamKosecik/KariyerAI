# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

KariyerAI is a full-stack job listing platform (Backend Engineer Case Study) where employers can register, publish job listings, and manage them through management panels. Features AI-powered content editing via Cerebras API, Elasticsearch full-text search, and a comprehensive monitoring stack.

## Tech Stack

- **Backend:** .NET 10, ASP.NET Core, EF Core, MediatR, FluentValidation, Mapster, Gridify
- **Frontend:** React 19, TypeScript 5, Vite, Tailwind CSS, React Query, i18next
- **Database:** PostgreSQL 16 (Pgpool-II), Dragonfly (Redis-compatible), Elasticsearch 9
- **AI:** Cerebras API (gpt-oss-120b)
- **Storage:** MinIO (S3-compatible)
- **Auth:** JWT (Access + Refresh Token)
- **Monitoring:** Prometheus, Grafana, Jaeger (OpenTelemetry), Seq
- **Container:** Docker Compose (15 services)

## Build & Run Commands

### Backend (.NET 10)
```bash
cd src && dotnet build                    # Build all projects
cd src && dotnet test                     # Run tests (15 test files)
cd src && dotnet run --project KariyerAI.API --urls http://localhost:5056  # Run API
cd src && dotnet ef migrations add <Name> --project KariyerAI.Infrastructure --startup-project KariyerAI.API
```

### Frontend (React + Vite + TypeScript)
```bash
cd frontend && npm install                # Install dependencies
cd frontend && npm run dev                # Dev server (port 5173, proxies /api to :5056)
cd frontend && npm run build              # Production build
cd frontend && npx tsc --noEmit           # Type check only
```

### Docker (full stack — 15 services)
```bash
cp .env.example .env
docker compose up -d --build              # Start everything
docker compose up -d postgres pgpool dragonfly elasticsearch seq minio  # Infra only
```

## Architecture

### Backend — Clean Architecture + CQRS
```
src/
├── KariyerAI.Domain/          # Entities, Enums, Interfaces, DomainEventRegistry (no dependencies)
├── KariyerAI.Application/     # CQRS via MediatR, DTOs, FluentValidation, DomainEvents, Behaviours
├── KariyerAI.Infrastructure/  # EF Core (PostgreSQL), Dragonfly (Redis), Elasticsearch, MinIO, Cerebras AI, JWT
├── KariyerAI.API/             # ASP.NET Controllers (Auth/Admin/Company/Public), Middleware, Program.cs
└── KariyerAI.Tests/           # xUnit + Moq + FluentAssertions
```

**Dependency flow:** API -> Application -> Domain <- Infrastructure

**Key patterns:**
- Each command/query has its own folder: `Command.cs`, `CommandHandler.cs`, `CommandValidator.cs`
- MediatR pipeline behaviours: ValidationBehaviour, LoggingBehaviour
- Repository pattern with UnitOfWork
- DomainEventRegistry singleton: entity changes trigger automatic cache invalidation + ES sync
- Cache-aside pattern for lookups (Dragonfly/Redis, 24h TTL)
- Background service (`ExpiredListingJob`) expires listings hourly

### Frontend — React + TypeScript
```
frontend/src/
├── api/           # Axios clients per resource
├── hooks/         # React Query hooks per resource
├── context/       # CompanyContext (auth state in localStorage)
├── components/    # layout/, common/, jobListing/, ai/, credits/
├── pages/         # auth/, company/, admin/, public/ (20 page components)
├── types/         # TypeScript interfaces matching backend DTOs
├── i18n/          # TR/EN translation files
└── utils/         # Constants, formatters
```

### API Controller Areas
- **Auth** (`api/auth`): Register, Login, Refresh, Revoke
- **Company** (`api/company/*`): Profile, Jobs CRUD, Publish/Republish/Deactivate, AI edit, Credits
- **Admin** (`api/admin/*`): Companies mgmt, Jobs mgmt, Credit allocation, Prohibited words, AI history
- **Public** (`api/public/*`): Search (Elasticsearch), Latest jobs, Job detail, Lookups (cached), Files

## Domain Model

### Entities (13)
- **Company:** phone (unique), name, address, listingCredits (default 2), aiCredits (default 50), logo
- **Job:** position, description, status (Draft/Active/Passive/Expired), qualityScore (1-5), salary, benefits, workType, expiresAt (15 days), viewCount, image
- **AdminUser:** admin panel authentication
- **ProhibitedWord:** banned words pool — changes trigger full scan of active listings
- **Province / District:** location lookups (cached)
- **Position / Benefit / WorkType:** job metadata lookups (cached)
- **AiCreditTransaction / ListingCreditTransaction:** credit usage history
- **RefreshToken:** JWT refresh token records
- **JobListingView:** per-view tracking for listings

### Enums
- `JobListingStatus`: Draft, Active, Passive, Expired
- `CreditTransactionType`: credit add/use types
- `AiFeatureType`: AI feature types

## Key Business Rules

- Same phone number cannot register twice
- Publishing consumes 1 listing credit; blocked if insufficient
- Listing expires 15 days after publish; can be republished (costs another credit)
- Draft listings are free and unlimited
- Quality Score (1-5): base 1, +1 workType, +1 salary, +1 benefits, +1 no prohibited words
- Prohibited word changes trigger `ProhibitedWordScanService` — rescans all active listings
- AI edit costs 1 AI credit per request; all calls logged to AiCreditTransaction
- Domain events handle: cache invalidation, Elasticsearch sync, quality score recalculation

## Configuration

- API keys and secrets go in `.env` (see `.env.example`) — never commit secrets
- `appsettings.json` has connection strings for PostgreSQL (via Pgpool), Dragonfly, Elasticsearch
- Cerebras config: BaseUrl, Model, ApiKey in `Cerebras` section
- JWT config: Secret, Issuer, Audience, token expiration settings
- Seed data (provinces, districts, positions, benefits, work types, prohibited words) auto-runs on first startup via `DataSeeder`

## Docker Compose Services (15)

PostgreSQL (5432), Pgpool-II (9999), Dragonfly (6379), Elasticsearch (9200), Seq (8081/5341), MinIO (9010/9011), Prometheus (9090), Grafana (3001), Jaeger (16686/4317), Portainer (9443), postgres-exporter (9187), pgpool-exporter (9719), elasticsearch-exporter (9114), API (5056), Frontend (3000)

## Monitoring URLs (local dev)

- Grafana: http://localhost:3001 (admin/admin)
- Prometheus: http://localhost:9090
- Jaeger: http://localhost:16686
- Seq: http://localhost:8081
- MinIO Console: http://localhost:9011 (minioadmin/minioadmin123)
- Portainer: https://localhost:9443
