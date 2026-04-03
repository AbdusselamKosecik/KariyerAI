# KariyerAI — Akilli Is Ilani Platformu

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![React 19](https://img.shields.io/badge/React-19-61DAFB?logo=react)](https://react.dev/)
[![TypeScript](https://img.shields.io/badge/TypeScript-5-3178C6?logo=typescript)](https://www.typescriptlang.org/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql)](https://www.postgresql.org/)
[![Elasticsearch](https://img.shields.io/badge/Elasticsearch-9-005571?logo=elasticsearch)](https://www.elastic.co/)
[![Docker](https://img.shields.io/badge/Docker_Compose-15_servis-2496ED?logo=docker)](https://docs.docker.com/compose/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

> **Backend Engineer Case Study** — Isverenlerin kayit olup is ilani yayinlayabildigi, AI destekli ilan duzenleme ozelliklerine sahip full-stack is ilani platformu.

---

## Proje Ozeti

KariyerAI, isverenlerin kayit olusturup is ilani yayinlayabildigi, ilanlari yonetebildigi ve yapay zeka ile ilan iceriklerini duzenleyebildigi bir is ilani platformudur.

**Temel Ozellikler:**
- Sirket kayit/giris sistemi (JWT Access + Refresh Token)
- Ilan olusturma, yayinlama, duzenleme ve yasam dongusu yonetimi (Draft -> Active -> Passive/Expired)
- AI destekli ilan icerigi duzenleme (Cerebras gpt-oss-120b)
- Elasticsearch ile full-text arama (Turkce dil destegi, wildcard)
- Ilan kalite skoru hesaplama (1-5 puan)
- Yasakli kelime yonetimi ve otomatik tarama
- Admin paneli ile sirket ve ilan yonetimi
- Kredi sistemi (ilan kredisi + AI kredisi)
- Coklu dil destegi (TR/EN — i18next)
- Kapsamli monitoring altyapisi (Prometheus, Grafana, Jaeger, Seq)

---

## Teknoloji Stack

| Katman | Teknolojiler |
|--------|-------------|
| **Backend** | .NET 10, ASP.NET Core, Entity Framework Core, MediatR (CQRS), FluentValidation, Mapster, Gridify |
| **Frontend** | React 19, TypeScript 5, Vite, Tailwind CSS, React Query (TanStack), i18next, Axios |
| **Veritabani** | PostgreSQL 16 + Pgpool-II (connection pooling), Dragonfly (Redis-compatible cache) |
| **Arama** | Elasticsearch 9 — full-text, wildcard, Turkce analyzer |
| **AI** | Cerebras API (gpt-oss-120b) — ilan icerigi duzenleme |
| **Depolama** | MinIO (S3-compatible) — logo ve ilan gorselleri |
| **Auth** | JWT (Access Token + Refresh Token), role-based (Company / Admin) |
| **Monitoring** | Prometheus, Grafana (dashboard), Jaeger (OpenTelemetry tracing), Seq (structured logging) |
| **Container** | Docker Compose — 15 servis (API, Frontend, PostgreSQL, Pgpool, Dragonfly, Elasticsearch, MinIO, Seq, Prometheus, Grafana, Jaeger, Portainer, 3x Exporter) |

---

## Mimari

### Clean Architecture + CQRS

```
+--------------------------------------------------------------+
|                        KariyerAI.API                         |
|              Controllers / Middleware / Program.cs            |
+--------------------------------------------------------------+
|                   KariyerAI.Application                      |
|         CQRS (MediatR) / DTOs / Validators / Services        |
+--------------------------------------------------------------+
|                     KariyerAI.Domain                         |
|           Entities / Enums / Interfaces / Events             |
+--------------------------------------------------------------+
|                  KariyerAI.Infrastructure                    |
|    EF Core / Redis / Elasticsearch / MinIO / JWT / AI        |
+--------------------------------------------------------------+
```

**Bagimlilik akisi:** `API -> Application -> Domain <- Infrastructure`

### Temel Tasarim Kaliplari

| Kalip | Aciklama |
|-------|----------|
| **CQRS** | Her komut/sorgu kendi klasorunde: `Command.cs`, `Handler.cs`, `Validator.cs` |
| **MediatR Pipeline** | `ValidationBehaviour`, `LoggingBehaviour` — cross-cutting concerns |
| **Repository + UnitOfWork** | Veri erisim soyutlamasi |
| **Domain Events** | `DomainEventRegistry` singleton — entity degisikliklerinde otomatik event tetikleme |
| **Cache-Aside** | Dragonfly (Redis) — lookup verisi 24 saat TTL, domain event ile invalidation |
| **Background Jobs** | `ExpiredListingJob` — saatlik calisarak suresi dolan ilanlari pasife ceker |

### Domain Events Akisi

```
Entity Degisikligi --> DomainEventRegistry --> Handler
                                                 |-- Cache Invalidation (Redis)
                                                 |-- Elasticsearch Sync
                                                 +-- Quality Score Recalculation
```

---

## API Endpoint'leri

### Auth — `api/auth`

| Method | Endpoint | Aciklama |
|--------|----------|----------|
| `POST` | `/api/auth/register` | Sirket kaydi |
| `POST` | `/api/auth/login` | Giris (JWT token doner) |
| `POST` | `/api/auth/refresh` | Access token yenileme |
| `POST` | `/api/auth/revoke` | Refresh token iptal |

### Company — `api/company/*` (JWT gerekli)

| Method | Endpoint | Aciklama |
|--------|----------|----------|
| `GET` | `/api/company/profile` | Profil bilgileri |
| `PUT` | `/api/company/profile` | Profil guncelleme |
| `POST` | `/api/company/profile/logo` | Logo yukleme (MinIO) |
| `GET` | `/api/company/profile/dashboard` | Dashboard istatistikleri |
| `GET` | `/api/company/jobs` | Ilan listesi (Gridify filtreleme/siralama) |
| `POST` | `/api/company/jobs` | Yeni ilan olusturma (Draft) |
| `GET` | `/api/company/jobs/{id}` | Ilan detayi |
| `PUT` | `/api/company/jobs/{id}` | Ilan guncelleme |
| `POST` | `/api/company/jobs/{id}/publish` | Ilani yayinla (kredi duser) |
| `POST` | `/api/company/jobs/{id}/republish` | Tekrar yayinla |
| `POST` | `/api/company/jobs/{id}/deactivate` | Ilani pasife cek |
| `POST` | `/api/company/jobs/{id}/image` | Ilan gorseli yukleme |
| `POST` | `/api/company/ai/edit-content` | AI ile ilan duzenleme (1 kredi) |
| `GET` | `/api/company/ai/history` | AI kullanim gecmisi |
| `GET` | `/api/company/credits` | Kredi bilgileri |
| `GET` | `/api/company/credits/history` | Kredi islem gecmisi |

### Admin — `api/admin/*` (Admin JWT gerekli)

| Method | Endpoint | Aciklama |
|--------|----------|----------|
| `POST` | `/api/admin/auth/login` | Admin girisi |
| `GET` | `/api/admin/companies` | Tum sirketler (Gridify) |
| `GET` | `/api/admin/companies/{id}` | Sirket detayi |
| `PUT` | `/api/admin/companies/{id}` | Sirket guncelleme |
| `GET` | `/api/admin/companies/{id}/dashboard` | Sirket dashboard |
| `GET` | `/api/admin/companies/{id}/listings` | Sirketin ilanlari |
| `POST` | `/api/admin/companies/{id}/logo` | Logo yukleme |
| `POST` | `/api/admin/companies/{id}/credits/listing` | Ilan kredisi ekleme |
| `POST` | `/api/admin/companies/{id}/credits/ai` | AI kredisi ekleme |
| `GET` | `/api/admin/companies/{id}/ai-history` | AI gecmisi |
| `GET` | `/api/admin/jobs` | Tum ilanlar (status filtre) |
| `GET` | `/api/admin/jobs/{id}` | Ilan detayi |
| `PUT` | `/api/admin/jobs/{id}` | Ilan guncelleme |
| `POST` | `/api/admin/jobs/{id}/publish` | Ilan yayinlama |
| `POST` | `/api/admin/jobs/{id}/deactivate` | Ilan pasife cekme |
| `POST` | `/api/admin/jobs/{id}/republish` | Tekrar yayinlama |
| `GET` | `/api/admin/prohibited-words` | Yasakli kelime listesi |
| `POST` | `/api/admin/prohibited-words` | Yasakli kelime ekleme |
| `DELETE` | `/api/admin/prohibited-words/{id}` | Yasakli kelime silme |

### Public — `api/public/*` (Auth gerektirmez)

| Method | Endpoint | Aciklama |
|--------|----------|----------|
| `GET` | `/api/public/search` | Elasticsearch full-text arama |
| `GET` | `/api/public/jobs/latest` | Son yayinlanan ilanlar |
| `GET` | `/api/public/jobs/{id}` | Ilan detayi (goruntulenme sayar) |
| `GET` | `/api/public/jobs/{id}/image` | Ilan gorseli |
| `GET` | `/api/public/files/{bucket}/{objectName}` | Dosya erisimi |
| `GET` | `/api/public/lookups/provinces` | Il listesi (cached) |
| `GET` | `/api/public/lookups/provinces/{id}/districts` | Ilce listesi (cached) |
| `GET` | `/api/public/lookups/positions` | Pozisyon listesi (cached) |
| `GET` | `/api/public/lookups/benefits` | Yan hak listesi (cached) |
| `GET` | `/api/public/lookups/worktypes` | Calisma turu listesi (cached) |

---

## Kurulum ve Calistirma

### On Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### 1. Hizli Baslangic (Docker Compose)

```bash
# Repo'yu klonla
git clone https://github.com/Abdusselam/KariyerAI.git
cd KariyerAI

# Environment dosyasini olustur
cp .env.example .env

# Tum servisleri baslat (15 container)
docker compose up -d --build

# Frontend: http://localhost:3000
# API:      http://localhost:5056
# Grafana:  http://localhost:3001
```

### 2. Gelistirme Ortami (Ayri Ayri)

```bash
# 1. Altyapi servislerini baslat
cp .env.example .env
docker compose up -d postgres pgpool dragonfly elasticsearch seq minio

# 2. Backend
cd src
dotnet build
dotnet run --project KariyerAI.API --urls http://localhost:5056

# 3. Frontend (yeni terminal)
cd frontend
npm install
npm run dev    # http://localhost:5173 -> proxy -> localhost:5056
```

### 3. Migration

```bash
cd src
dotnet ef migrations add <MigrationName> \
  --project KariyerAI.Infrastructure \
  --startup-project KariyerAI.API
```

> **Not:** Ilk calistirmada `DataSeeder` otomatik olarak il, ilce, pozisyon, yan hak, calisma turu ve yasakli kelime seed verilerini yukler.

---

## Docker Compose Servisleri

| Servis | Image | Port | Aciklama |
|--------|-------|------|----------|
| **postgres** | `postgres:16-alpine` | `5432` | Ana veritabani |
| **pgpool** | `bitnami/pgpool:4` | `9999` | Connection pooling & load balancing |
| **dragonfly** | `dragonflydb/dragonfly` | `6379` | Redis-compatible cache (lookup 24h TTL) |
| **elasticsearch** | `elasticsearch:9.0.0` | `9200` | Full-text arama motoru |
| **seq** | `datalust/seq` | `8081` (UI), `5341` (ingestion) | Structured logging |
| **minio** | `minio/minio` | `9010` (API), `9011` (console) | S3-compatible dosya depolama |
| **prometheus** | `prom/prometheus` | `9090` | Metrik toplama |
| **grafana** | `grafana/grafana` | `3001` | Dashboard & gorsellestirme |
| **jaeger** | `jaegertracing/all-in-one` | `16686` (UI), `4317` (OTLP) | Distributed tracing |
| **portainer** | `portainer/portainer-ce` | `9443` | Container yonetimi |
| **postgres-exporter** | `postgres-exporter` | `9187` | PostgreSQL metrikleri |
| **pgpool-exporter** | `pgpool2_exporter` | `9719` | Pgpool metrikleri |
| **elasticsearch-exporter** | `elasticsearch-exporter` | `9114` | ES metrikleri |
| **api** | `KariyerAI.API (build)` | `5056` | .NET 10 API |
| **frontend** | `Frontend (build)` | `3000` | React SPA (Nginx) |

**Varsayilan Kimlik Bilgileri** (`.env.example`):

| Servis | Kullanici | Sifre |
|--------|-----------|-------|
| PostgreSQL | `postgres` | `postgres` |
| Pgpool Admin | `pgpool` | `pgpool` |
| Dragonfly | — | `dragonfly123` |
| MinIO | `minioadmin` | `minioadmin123` |
| Grafana | `admin` | `admin` |
| Seq | — | `admin` |
| Portainer | `admin` | `admin123456789` |

---

## Veritabani Semasi

### Ana Entity'ler

```
+---------------+       +--------------------+       +----------------+
|    Company    | 1---N |        Job         | N---N |    Benefit     |
|---------------|       |--------------------|       +----------------+
| Name          |       | Description        |
| Phone (UK)    |       | Status (Enum)      |       +----------------+
| Address       |       | QualityScore       | N---1 |   Position     |
| ListingCreds  |       | Salary             |       +----------------+
| AiCredits     |       | ExpiresAt          |
| Logo          |       | ViewCount          |       +----------------+
| Province      |       | WorkType           | N---1 |   WorkType     |
| District      |       | Image              |       +----------------+
+---------------+       +--------------------+
                               |
                        +------+-------+
                        |JobListingView|  (goruntulenme kaydi)
                        +--------------+
```

### Tum Entity'ler

| Entity | Aciklama |
|--------|----------|
| `Company` | Isveren bilgileri — ad, telefon (unique), adres, kredi bakiyeleri |
| `Job` | Is ilani — pozisyon, aciklama, durum, kalite skoru, yayin suresi |
| `AdminUser` | Yonetici kullanici |
| `ProhibitedWord` | Yasakli kelime havuzu |
| `Province` | Il |
| `District` | Ilce (Province'a bagli) |
| `Position` | Pozisyon tanimlari (Yazilim Uzmani, Muhasebe Elemani vb.) |
| `Benefit` | Yan haklar (Yol, Yemek vb.) |
| `WorkType` | Calisma turleri (Tam Zamanli, Part Time vb.) |
| `AiCreditTransaction` | AI kredi islem gecmisi |
| `ListingCreditTransaction` | Ilan kredi islem gecmisi |
| `RefreshToken` | JWT refresh token kaydi |
| `JobListingView` | Ilan goruntulenme kaydi |

### Enum'lar

| Enum | Degerler |
|------|----------|
| `JobListingStatus` | `Draft`, `Active`, `Passive`, `Expired` |
| `CreditTransactionType` | Kredi ekleme/kullanma turleri |
| `AiFeatureType` | AI ozellik turleri |

---

## Is Kurallari

### Sirket (Company)
- Telefon numarasi **unique** — ayni numara ile tekrar kayit olunamaz
- Kayit aninda **2 ilan kredisi** + **50 AI kredisi** yuklenir
- Profil guncelleme ve logo yukleme (MinIO)

### Ilan (Job) Yasam Dongusu

```
         +---------------------------------------------+
         |                                             |
         v                                             |
      Draft ---publish---> Active ---15 gun---> Expired
                             |                         |
                         deactivate               republish
                             |                         |
                             v                         |
                          Passive ---------------------+
```

- **Draft:** Sinirsiz taslak ilan olusturulabilir (kredi harcamaz)
- **Publish:** Yayinlama 1 ilan kredisi duser; yetersiz kredide engellenir
- **Sure:** Yayinlanan ilan 15 gun aktif kalir, ardindan `Expired` olur
- **Republish:** Suresi dolan veya pasif ilan tekrar yayinlanabilir (1 kredi)
- `ExpiredListingJob` arka plan servisi saatlik calisarak suresi dolmus ilanlari otomatik pasife ceker

### Kalite Skoru (0-5 Puan)

| Kriter | Puan |
|--------|------|
| Temel skor | **0** |
| Calisma turu belirtilmesi | **+1** |
| Ucret bilgisi belirtilmesi | **+1** |
| Yan haklar belirtilmesi | **+1** |
| Ilan aciklamasinda yasakli kelime bulunmamasi | **+2** |
| **Maksimum** | **5** |

### Yasakli Kelimeler
- Admin panelinden yonetilir (ekleme/silme)
- Yasakli kelime listesi degistiginde **tum aktif ilanlar taranir** (`ProhibitedWordScanService`)
- Kalite skorlari otomatik guncellenir
- Cache, domain event ile invalidate edilir

### AI Duzenleme
- Her AI istegi **1 AI kredisi** harcar
- Cerebras API (gpt-oss-120b) uzerinden ilan icerigi duzenleme
- Yasakli kelimeler haric tutularak icerik iyilestirilir
- Tum AI islemleri `AiCreditTransaction` tablosunda loglanir

---

## Monitoring

| Arac | URL | Aciklama |
|------|-----|----------|
| **Grafana** | [http://localhost:3001](http://localhost:3001) | Infrastructure Overview dashboard — PostgreSQL, Elasticsearch, Dragonfly metrikleri |
| **Prometheus** | [http://localhost:9090](http://localhost:9090) | Metrik toplama ve sorgulama (PromQL) |
| **Jaeger** | [http://localhost:16686](http://localhost:16686) | Distributed tracing (OpenTelemetry) — API request izleme |
| **Seq** | [http://localhost:8081](http://localhost:8081) | Structured logging — Serilog entegrasyonu |
| **MinIO Console** | [http://localhost:9011](http://localhost:9011) | Dosya depolama yonetimi |
| **Portainer** | [https://localhost:9443](https://localhost:9443) | Docker container yonetimi |

### OpenTelemetry Entegrasyonu

API, OpenTelemetry ile enstrumante edilmistir:
- HTTP request tracing
- EF Core query tracing
- Elasticsearch call tracing
- Jaeger'a OTLP gRPC uzerinden export

---

## Test

```bash
cd src
dotnet test                                        # Tum testleri calistir
dotnet test --logger "console;verbosity=detailed"  # Detayli cikti
```

- **Framework:** xUnit + Moq + FluentAssertions
- **15 test dosyasi** — Unit ve integration testler
- Handler, validator ve servis testleri

---

## Proje Yapisi

```
KariyerAI/
├── src/
│   ├── KariyerAI.Domain/              # Entities, Enums, Interfaces, Events
│   │   ├── Entities/                   #   Company, Job, AdminUser, ProhibitedWord...
│   │   ├── Enums/                      #   JobListingStatus, CreditTransactionType...
│   │   ├── Common/                     #   DomainEventRegistry, IDomainEvent
│   │   └── Interfaces/                 #   Repository & service contracts
│   │
│   ├── KariyerAI.Application/         # CQRS Commands/Queries, DTOs, Behaviours
│   │   ├── Features/                   #   Auth, Company, Jobs, Admin, AI, Search...
│   │   ├── DomainEvents/              #   Event handlers (cache, ES sync)
│   │   ├── Behaviours/                #   ValidationBehaviour, LoggingBehaviour
│   │   └── DTOs/                      #   Request/Response modelleri
│   │
│   ├── KariyerAI.Infrastructure/      # Concrete implementations
│   │   ├── Persistence/               #   EF Core DbContext, Migrations, Repositories
│   │   ├── Services/                  #   Redis, Elasticsearch, MinIO, Cerebras AI
│   │   ├── BackgroundJobs/            #   ExpiredListingJob
│   │   ├── Auth/                      #   JWT token generation
│   │   └── Middleware/                #   Exception handling, logging
│   │
│   ├── KariyerAI.API/                 # ASP.NET Core Web API
│   │   ├── Controllers/
│   │   │   ├── Auth/                  #   AuthController (register, login, refresh)
│   │   │   ├── Admin/                 #   Companies, Jobs, Settings (prohibited words)
│   │   │   ├── Company/              #   Profile, Jobs, AI, Credits
│   │   │   └── Public/               #   Search, Jobs, Lookups, Files
│   │   └── Program.cs                #   DI registration, middleware pipeline
│   │
│   └── KariyerAI.Tests/              # xUnit test projesi
│
├── frontend/                          # React + TypeScript + Vite
│   └── src/
│       ├── api/                       #   Axios HTTP clients
│       ├── hooks/                     #   React Query hooks
│       ├── context/                   #   CompanyContext (auth state)
│       ├── components/                #   Layout, common, jobListing, ai, credits
│       ├── pages/
│       │   ├── auth/                  #   Login, Register
│       │   ├── company/              #   Dashboard, Jobs, AI, Credits, Profile
│       │   ├── admin/                #   Dashboard, Companies, Jobs, Settings
│       │   └── public/               #   Home, Search, JobDetail
│       ├── types/                     #   TypeScript interfaces
│       └── i18n/                      #   TR/EN ceviri dosyalari
│
├── infrastructure/                    # DevOps yapilandirma dosyalari
│   ├── prometheus/                    #   prometheus.yml
│   └── grafana/                       #   Provisioning & dashboard JSON
│
├── docker-compose.yml                 # 15 servis tanimi
└── .env.example                       # Environment degiskenleri sablonu 
```

---

## Ekstra Ozellikler

Ek ozellikler gelistirilmistir:

| Ozellik | Aciklama |
|---------|----------|
| **AI ile Ilan Duzenleme** | Cerebras API (gpt-oss-120b) entegrasyonu — yasakli kelimeler haric ilan icerigi iyilestirme |
| **Coklu Dil (i18n)** | Turkce ve Ingilizce arayuz destegi (i18next) |
| **Domain Events** | Entity degisikliklerinde otomatik cache invalidation + Elasticsearch senkronizasyonu |
| **Gridify Entegrasyonu** | Tum listeleme endpoint'lerinde dinamik filtreleme, siralama ve sayfalama |
| **MinIO Dosya Depolama** | S3-uyumlu nesne depolama — sirket logosu ve ilan gorselleri |
| **OpenTelemetry + Jaeger** | Distributed tracing — API isteklerini uctan uca izleme |
| **Prometheus + Grafana** | Infrastructure monitoring — PostgreSQL, Elasticsearch, Dragonfly metrikleri |
| **Seq Structured Logging** | Serilog ile zengin structured log kayitlari |
| **Pgpool-II** | PostgreSQL connection pooling ve load balancing |
| **Dragonfly** | Redis-uyumlu, yuksek performansli cache (lookup verisi 24h TTL) |
| **Health Check Endpoint'leri** | `/health` endpoint ile servis saglik kontrolu |
| **Admin Paneli** | Sirket yonetimi, ilan yonetimi, kredi yonetimi, yasakli kelime yonetimi |
| **Kredi Sistemi** | Ilan kredisi + AI kredisi — islem gecmisi takibi |
| **Ilan Goruntulenme Sayaci** | `JobListingView` ile ilan goruntulenme istatistikleri |
| **Portainer** | Docker container yonetim arayuzu |

---

## Gelistirici Notlari

- API varsayilan olarak `http://localhost:5056` portunda calisir
- Frontend dev server `http://localhost:5173` portunda calisir ve API'ye proxy yapar
- Seed veriler (il, ilce, pozisyon, yan hak, calisma turu, yasakli kelimeler) ilk calistirmada otomatik yuklenir
- Lookup veriler Redis'te 24 saat TTL ile cache'lenir
- `.env` dosyasindaki `CEREBRAS_API_KEY` degerini kendi API anahtarinizla degistirin

---

<p align="center">
  <b>KariyerAI</b> — Backend Engineer Case Study<br>
  .NET 10 | React 19 | Clean Architecture | CQRS | AI-Powered
</p>
