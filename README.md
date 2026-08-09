# SaccoCore

SaccoCore is a core banking platform for a SACCO (Savings and Credit Co-operative). It manages
members, savings accounts, share accounts, loans (application → guarantor vetting → approval →
disbursement → repayment/amortization), M-Pesa payment collection, arrears/penalty processing, and
portfolio reporting.

The solution is split into a .NET "core" (API + Clean Architecture layers), two web front ends, a
cross-platform mobile app, and a standalone Node notification microservice.

## Architecture

```
                         ┌───────────────────────────┐
                         │      SaccoCore.Api         │  ASP.NET Core Web API (net10.0)
                         │  Controllers, Swagger,     │
                         │  API versioning, Hangfire  │
                         └─────────────┬─────────────┘
                                       │ calls
                         ┌─────────────▼─────────────┐
                         │  SaccoCore.Application     │  Use cases (CQRS via MediatR),
                         │  Commands/Queries,         │  validation, mapping
                         │  Validators, DTOs          │
                         └─────────────┬─────────────┘
                                       │ depends on
                         ┌─────────────▼─────────────┐
                         │    SaccoCore.Domain        │  Entities, value objects,
                         │  (no external dependencies)│  domain logic, exceptions
                         └─────────────▲─────────────┘
                                       │ implements interfaces from Application
                         ┌─────────────┴─────────────┐
                         │  SaccoCore.Infrastructure  │  EF Core + SQL Server, Hangfire jobs,
                         │                            │  M-Pesa Daraja client, current user/time
                         └───────────────────────────┘

  Clients of SaccoCore.Api:                     Independent service:
  ┌──────────────────────┐  ┌──────────────────┐  ┌────────────────────────────┐
  │ SaccoCore.Web.Angular │  │ SaccoCore.Web.React│  │ SaccoCore.NotificationService│
  │ Staff ops portal      │  │ Reporting dashboard│  │ Node/Express/TS + Postgres   │
  └──────────────────────┘  └──────────────────┘  │ SMS/email dispatch service   │
  ┌──────────────────────┐                        └────────────────────────────┘
  │ SaccoCore.Mobile      │
  │ .NET MAUI member app  │
  └──────────────────────┘
```

`SaccoCore.NotificationService` is **not** currently wired into the .NET backend (no HTTP client
call to it exists yet in `SaccoCore.Api`/`SaccoCore.Infrastructure`). It runs and is deployed
independently, with its own Postgres database, and is intended to be called by the API or by the
Hangfire background jobs (e.g. `ArrearsCalculationJob`) once that integration is built.

Six .NET projects are part of the Visual Studio solution (`SaccoCore.slnx`): `SaccoCore.Api`,
`SaccoCore.Api.Tests`, `SaccoCore.Application`, `SaccoCore.Domain`, `SaccoCore.Infrastructure`,
`SaccoCore.Mobile`. The two web front ends and the notification service are standalone npm
projects living under `src/` alongside them.

## Projects

| Project | Path | Type | What it does |
|---|---|---|---|
| `SaccoCore.Domain` | `src/SaccoCore.Domain` | Class library | Domain model: `Member`, `Loan`, `SavingsAccount`, `ShareAccount`, `Guarantor`, loan products, amortization calculators (flat-rate & reducing-balance), penalty/eligibility policies, domain exceptions. No dependencies on any other project. |
| `SaccoCore.Application` | `src/SaccoCore.Application` | Class library | Use cases as MediatR commands/queries (`ApplyForLoan`, `ApproveLoan`, `PostRepayment`, `CreateMember`, `Deposit`, `GetLoanSchedule`, `GetPortfolioAtRisk`, `GetLoanAging`, `GetGuarantorCapacity`, `GetMemberBalance`, etc.), FluentValidation validators, AutoMapper profiles, and the abstractions (`IApplicationDbContext`, `IMpesaService`, `ICurrentUserService`, ...) that Infrastructure implements. |
| `SaccoCore.Infrastructure` | `src/SaccoCore.Infrastructure` | Class library | EF Core `ApplicationDbContext` + entity configurations (SQL Server), audit interceptor, `MpesaDarajaService` (M-Pesa STK push HTTP client), Hangfire job scheduling (`InterestAccrualJob`, `ArrearsCalculationJob`), sequence number generation. |
| `SaccoCore.Api` | `src/SaccoCore.Api` | ASP.NET Core Web API | HTTP surface: versioned (`api/v1/...`) controllers for Members, Loans, Savings, Guarantors, Payments (M-Pesa STK push + callback), Reports. Swagger/OpenAPI, Serilog console logging, global exception-handling middleware, Hangfire dashboard at `/hangfire`, CORS for the two web front ends. |
| `SaccoCore.Api.Tests` | `src/SaccoCore.Api.Tests` | xUnit test project | FluentValidation validator unit tests plus `WebApplicationFactory<Program>` integration tests that exercise the real ASP.NET Core pipeline (DI, EF Core, exception middleware) against a real SQL Server database. |
| `SaccoCore.Mobile` | `src/SaccoCore.Mobile` | .NET MAUI app | Cross-platform (Android/iOS/MacCatalyst/Windows) member-facing app: check savings/loan balance, apply for a loan, trigger an M-Pesa STK push repayment. Talks to `SaccoCore.Api` via a typed `HttpClient`. |
| `SaccoCore.Web.Angular` | `src/SaccoCore.Web.Angular` | Angular 22 SPA | Internal staff **ops portal**: member management, loan application/approval workspace, savings, guarantor capacity checks. |
| `SaccoCore.Web.React` | `src/SaccoCore.Web.React` | React 19 + Vite SPA | **Reporting dashboard**: portfolio-at-risk, loan aging, and loan schedule views, charted with Recharts. |
| `SaccoCore.NotificationService` | `src/SaccoCore.NotificationService` | Node/Express/TS microservice | Standalone SMS/email notification service (loan due-date reminders, arrears alerts) with its own Postgres-backed `notifications` table, Africa's Talking SMS integration, and SMTP email via Nodemailer. Internal-API-key protected. |

## Tech stack

**Backend (.NET)**
- .NET 10 / C# (`Nullable` + `ImplicitUsings` enabled everywhere)
- ASP.NET Core Web API, `Asp.Versioning` (URL-segment API versioning: `api/v{version}/...`)
- MediatR (CQRS), FluentValidation, AutoMapper
- Entity Framework Core 10 + SQL Server (`Microsoft.EntityFrameworkCore.SqlServer`)
- Hangfire (SQL Server storage) for recurring background jobs, dashboard at `/hangfire`
- Serilog (console sink) for structured logging
- Swashbuckle/Swagger for OpenAPI docs (Development only)
- xUnit + `Microsoft.AspNetCore.Mvc.Testing` for validator unit tests and full-pipeline integration tests (`SaccoCore.Api.Tests`)

**Mobile**
- .NET MAUI (net10.0-android / -ios / -maccatalyst / -windows), CommunityToolkit.Mvvm (MVVM)

**Web — Angular ops portal**
- Angular 22, standalone components, RxJS, Vitest for unit tests

**Web — React reporting dashboard**
- React 19, TypeScript, Vite 8, React Router 7, Axios, Recharts, Oxlint
- Vitest + React Testing Library + `@testing-library/jest-dom` for unit/component tests

**Notification microservice**
- Node.js + Express 5 + TypeScript, `pg` (node-postgres) against PostgreSQL, Zod for request
  validation, Nodemailer (SMTP) for email, Africa's Talking HTTP API for SMS, Pino for structured
  logging

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (for `SaccoCore.Api`, `.Application`,
  `.Domain`, `.Infrastructure`, `.Mobile`)
- SQL Server — either LocalDB (Windows, ships with Visual Studio) or a full/Express/Docker instance
- [Node.js](https://nodejs.org/) 20+ and npm (for the Angular app, React app, and NotificationService)
- PostgreSQL 14+ (for `SaccoCore.NotificationService`)
- For mobile: the MAUI workload (`dotnet workload install maui`) and platform SDKs
  (Android SDK / Xcode for iOS & MacCatalyst / Windows App SDK)
- Visual Studio 2022 (17.14+) or `dotnet` CLI — open `SaccoCore.slnx` for the .NET projects

## Getting started

### 1. Backend API (`SaccoCore.Api`)

The `InitialCreate` EF Core migration is committed under `SaccoCore.Api/Persistence/Migrations`,
so a fresh clone only needs the database *updated*, not a new migration generated:

```bash
# from src/SaccoCore.Api
dotnet restore
dotnet ef database update --project ../SaccoCore.Infrastructure --startup-project .
dotnet run --urls http://localhost:5089
```

(`dotnet ef` requires the `Microsoft.EntityFrameworkCore.Design` package on the startup project —
already referenced on `SaccoCore.Api` for exactly this. If you ever add a schema change, regenerate
with `dotnet ef migrations add <Name> --project ../SaccoCore.Infrastructure --startup-project . --output-dir Persistence/Migrations`.)

`launchSettings.json` defaults to `https://localhost:7104` / `http://localhost:5089`; the three
clients (Angular, React, Mobile) are all configured for `http://localhost:5089`, so running with
`--urls http://localhost:5089` (or just `dotnet run` and using the http profile) is what lines up
with them out of the box. Swagger UI is at `/swagger` in Development. Hangfire dashboard is at
`/hangfire` (currently allows all access — see the `AllowAllHangfireDashboardAuthFilter` note in
`Program.cs`; lock this down before deploying).

### 2. Angular ops portal (`SaccoCore.Web.Angular`)

```bash
# from src/SaccoCore.Web.Angular
npm install
npm start        # ng serve, http://localhost:4200
npm run build     # production build -> dist/SaccoCore.Web.Angular
npm test          # vitest
```

API base URL is set in `src/environments/environment.ts` (dev) and `environment.prod.ts` (prod) —
not via `.env`.

### 3. React reporting dashboard (`SaccoCore.Web.React`)

```bash
# from src/SaccoCore.Web.React
cp .env.example .env   # set VITE_API_BASE_URL
npm install
npm run dev        # vite dev server, http://localhost:5173
npm run build       # tsc -b && vite build -> dist/
npm run lint         # oxlint
npm test              # vitest run
```

### 4. Mobile app (`SaccoCore.Mobile`)

```bash
# from src/SaccoCore.Mobile
dotnet workload install maui   # first time only
dotnet build -f net10.0-android   # or -ios / -maccatalyst / -windows10.0.19041.0
```

The API base URL is hard-coded in `MauiProgram.cs` (`http://localhost:5089/api/v1/`) — point it
at a reachable host (not `localhost`) when running on a device/emulator rather than the desktop.

### 5. Notification service (`SaccoCore.NotificationService`)

```bash
# from src/SaccoCore.NotificationService
cp .env.example .env   # fill in DATABASE_URL, SMTP, SMS provider, INTERNAL_API_KEY
npm install
npm run migrate     # applies src/db/schema.sql to Postgres
npm run dev          # ts-node-dev, http://localhost:4000
npm run build         # tsc -> dist/
npm start              # node dist/index.js
```

Requires a Postgres database to already exist (`CREATE DATABASE sacco_notifications;`) before
running `npm run migrate`.

## Configuration reference

### `SaccoCore.Api` — `appsettings.json` / `appsettings.Development.json`

| Key | Purpose | Default (checked in) |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string, used by both EF Core and Hangfire storage | `Server=(localdb)\mssqllocaldb;Database=SaccoCoreDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True` (Windows LocalDB) |
| `MpesaDaraja:ConsumerKey` / `ConsumerSecret` | Safaricom Daraja app credentials | empty — must be set |
| `MpesaDaraja:ShortCode` / `Passkey` | STK push till/paybill number and passkey | empty — must be set |
| `MpesaDaraja:CallbackUrl` | Publicly reachable URL Safaricom posts the STK push result to | empty — must be set |
| `MpesaDaraja:BaseUrl` | Daraja API base URL | `https://sandbox.safaricom.co.ke` |
| `Cors:AllowedOrigins` | Origins allowed to call the API | `http://localhost:4200`, `http://localhost:5173` (Angular, React) |
| `Serilog:*` | Log level / sinks | Console sink, `Information`, `Microsoft.*` at `Warning` |

For a non-LocalDB SQL Server (e.g. Docker, Azure SQL), override `ConnectionStrings:DefaultConnection`
via `appsettings.Development.json`, a `dotnet user-secrets` entry, or the
`ConnectionStrings__DefaultConnection` environment variable — don't commit real credentials into
`appsettings.json`.

### `SaccoCore.NotificationService` — `.env` (see `.env.example`)

| Key | Purpose | Default |
|---|---|---|
| `NODE_ENV` | `development` \| `production` | `development` |
| `PORT` | HTTP port | `4000` |
| `LOG_LEVEL` | Pino log level | `info` |
| `DATABASE_URL` | Postgres connection string | `postgresql://postgres:postgres@localhost:5432/sacco_notifications` |
| `SMTP_HOST` / `SMTP_PORT` / `SMTP_USER` / `SMTP_PASSWORD` | Outbound mail relay | empty — must be set for email to work |
| `SMTP_FROM` | From address for outgoing email | `notifications@saccocore.local` |
| `SMS_PROVIDER_USERNAME` | Africa's Talking username (`sandbox` in sandbox) | `sandbox` |
| `SMS_PROVIDER_API_KEY` | Africa's Talking API key | empty — must be set for SMS to work |
| `SMS_PROVIDER_SENDER_ID` | Approved sender/short code | empty |
| `SMS_PROVIDER_BASE_URL` | Africa's Talking API base URL | `https://api.sandbox.africastalking.com` |
| `INTERNAL_API_KEY` | Shared secret required on the `X-Internal-Api-Key` header for all `/api/notifications/*` routes | empty — must be set, service rejects all requests if unset |

### `SaccoCore.Web.React` — `.env` (see `.env.example`)

| Key | Purpose | Default |
|---|---|---|
| `VITE_API_BASE_URL` | Base URL of `SaccoCore.Api` | `http://localhost:5089/api/v1` |

### `SaccoCore.Web.Angular` — `src/environments/*.ts`

Not `.env`-driven; edit `environment.ts` (dev) / `environment.prod.ts` (prod) directly:

```ts
export const environment = {
  production: false,
  apiBaseUrl: 'http://localhost:5089/api/v1',
};
```

## Docker

There is currently **no Dockerfile or docker-compose setup in this repository** — all projects run
directly on the host today (`dotnet run` / `npm run dev`) against a local SQL Server (LocalDB) and
local PostgreSQL instance. If you containerize this stack, you'd typically need:

- A SQL Server container (e.g. `mcr.microsoft.com/mssql/server`) for `SaccoCore.Api` +
  Hangfire storage, replacing the LocalDB connection string
- A PostgreSQL container for `SaccoCore.NotificationService`
- An image per deployable: `SaccoCore.Api` (ASP.NET Core), `SaccoCore.NotificationService`
  (Node), and optionally static-file images for the built Angular/React `dist/` output

None of that exists yet — treat the above as a starting point if/when Docker support is added, not
as documentation of something already in the repo.

## Solution-wide commands

```bash
# from the repo root, using SaccoCore.slnx (the 6 .NET projects)
dotnet restore
dotnet build
dotnet test   # runs SaccoCore.Api.Tests; requires a migrated SaccoCoreDb reachable via
              # the DefaultConnection string (integration tests hit it directly)
```
