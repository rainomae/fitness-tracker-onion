# Fitness & Nutrition Tracker — Clean / Onion Architecture

ASP.NET Core 10 web app (MVC + versioned REST API + Swagger) for fitness and
nutrition tracking, built with a **full Clean / Onion architecture**: domain at
the centre, dependencies pointing inward through interfaces. Adds a business
layer (`App.BLL`) with its own DTOs, `App.Contracts.BLL/DAL` interfaces, the
repository + UnitOfWork pattern, layer-to-layer mappers, and xUnit integration
tests (`WebApplicationFactory` + SQLite). JWT + refresh-token auth, IDOR-safe
controllers, i18n (UI + DB), and a separate Vue 3 SPA client.

> **Part of a 3-stage architecture series** — the same application rebuilt in
> three progressively stricter styles:
>
> | Repo | Architecture |
> |---|---|
> | **fitness-tracker-ntier** | N-tier / layered — controllers straight onto EF `DbContext` |
> | **fitness-tracker-onion** (this repo) | Clean / Onion — BLL, contracts, repositories, UnitOfWork, dependency inversion |
> | **fitness-tracker-modular** | Modular monolith — isolated modules, MediatR, schema-per-module |

## Test accounts

Seeded on first run.

| Role | Email | Password |
|---|---|---|
| Admin | `admin@fitness.ee` | `Kala.12345` |
| Coach | `coach@fitness.ee` | `Kala.12345` |
| Trainee | `trainee@fitness.ee` | `Kala.12345` |

## Project structure

Clean / Onion architecture:

- `App.Domain/` — domain entities, identity (`AppUser`, `AppRole`).
- `App.DAL.EF/` — EF Core (PostgreSQL) `DbContext`, repositories, UnitOfWork, seeding.
- `App.Contracts.DAL/`, `App.Contracts.BLL/` — repository / service interfaces.
- `App.BLL/` — services, BLL DTOs, mappers.
- `App.DTO/` — public API DTOs (versioned).
- `App.Resources/` — `.resx` translation files (Estonian + English).
- `Base.*` — generic base classes for repositories, UOW, entities.
- `WebApp/` — ASP.NET Core 10 MVC + Web API (JWT, Swagger, versioned `/api/v1.0/*`), admin area.
- `App.Test/` — xUnit integration tests (`WebApplicationFactory` + SQLite in-memory).
- `client/` — Vue 3 + Vite + TypeScript SPA (mirrors every MVC page 1:1, full i18n).
- `Dockerfile`, `docker-compose.yml`, `.gitlab-ci.yml` — CI/CD deploying backend + client to the VPS.

## Features

- Trainee: log workouts, meals, health metrics, goals; connect with a coach; view active workout & meal plans with Chart.js trends; see past coaches.
- Coach: accept trainee requests; view each trainee's overview; create/edit workout & meal plans; leave feedback on specific workouts/health entries; disconnect from trainees; see past trainees; add new exercises.
- Admin: manage users (list, edit role/name, delete, with safeguard preventing role change for coaches with active trainees), exercises, ingredients, meals, coach-trainee relations.
- Full CRUD on Workouts, Meals, HealthEntries, Goals, WorkoutPlans, MealPlans, Feedbacks via BLL services.
- JWT + refresh token auth, IDOR-safe controllers (user-owned filtering on every query).
- Integration tests cover the main API flows.

## Configuration

The production `WebApp/appsettings.json` ships with a **placeholder** JWT signing
key (`REPLACE_IN_PRODUCTION_VIA_USER_SECRETS_OR_ENV`). In production the real key
must be supplied out-of-band:

```bash
dotnet user-secrets set "JWT:Key" "<your-long-random-key>"
# or via environment variable
export JWT__Key="<your-long-random-key>"
```

Local development works out of the box — a dev-only key lives in
`appsettings.Development.json`. The same applies to the Postgres connection
string (local `postgres:postgres` default).

## Run locally

```bash
docker compose up --build
```

Backend on `http://localhost:8083`, client on `http://localhost:8084`, Postgres on `host.docker.internal:5432` (database `fitness_tracker_onion`).

## Run tests

```bash
dotnet test FitnessTracker.slnx
```
