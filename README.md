# Satellite Scheduler

![CI](https://github.com/joshmgrey/satellite-scheduler/actions/workflows/ci.yml/badge.svg) ![CodeQL](https://github.com/joshmgrey/satellite-scheduler/actions/workflows/codeql.yml/badge.svg)

A REST API for scheduling contact windows ("passes") between satellites and ground stations, built with ASP.NET Core on .NET 10, Entity Framework Core, and PostgreSQL.

The goal is to model a simplified version of satellite ground operations: tracking satellites and ground stations, scheduling passes without conflicts, and recording basic telemetry.

> **Status:** Core API complete. Authentication and an Angular dashboard are next. See the roadmap below.

## Tech Stack

- **Backend:** ASP.NET Core Web API (.NET 10, C#)
- **Data:** Entity Framework Core with PostgreSQL
- **Testing:** xUnit
- **Containers:** Multi-stage Dockerfile and Docker Compose (API + PostgreSQL)
- **Frontend (planned):** Angular

## Features

- **Satellites:** create, view, update, and delete satellites (name, NORAD ID, orbit type, status), with unique NORAD IDs
- **Ground stations:** manage stations with location, antenna band, and active status, with unique names
- **Passes:** schedule contact windows between a satellite and a ground station
  - Rejects passes that overlap another pass at the same ground station
  - Rejects passes that overlap another pass for the same satellite
  - Allows back-to-back passes (one ending exactly when the next begins)
  - Requires an active satellite and an active ground station
  - Cancelled passes free up their time slot
- **Telemetry:** record and query satellite health readings (battery, temperature, signal strength), including recent and latest readings
- **Validation:** request validation returns `400`, missing resources return `404`, and conflicts return `409`

## API Endpoints

| Resource | Method | Route |
|---|---|---|
| Satellites | GET, POST | `/api/satellites` |
| | GET, PUT, DELETE | `/api/satellites/{id}` |
| Ground stations | GET, POST | `/api/groundstations` |
| | GET, PUT, DELETE | `/api/groundstations/{id}` |
| Passes | GET, POST | `/api/passes` (filter with `?groundStationId=` or `?satelliteId=`) |
| | GET | `/api/passes/{id}` |
| | POST | `/api/passes/{id}/cancel` |
| Telemetry | GET, POST | `/api/satellites/{satelliteId}/telemetry` (`?limit=`, default 50, max 500) |
| | GET | `/api/satellites/{satelliteId}/telemetry/latest` |
| | GET | `/api/satellites/{satelliteId}/telemetry/{id}` |

## Project Structure

```
satellite-scheduler/
├── src/
│   └── SatelliteScheduler.Api/      # ASP.NET Core Web API
│       ├── Controllers/
│       ├── Models/
│       ├── Dtos/
│       ├── Services/                # Business logic and scheduling rules
│       ├── Exceptions/
│       ├── Data/                    # EF Core DbContext
│       ├── Migrations/
│       └── Dockerfile
├── tests/
│   └── SatelliteScheduler.Tests/    # xUnit tests
├── docker-compose.yml
└── .env.example
```

## Getting Started

### Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (only needed for Option 2 and running tests)

### Configure environment variables

Database credentials are kept out of source control. Copy the example file and set your own values:

```bash
cp .env.example .env
```

### Option 1: Run with Docker (recommended)

```bash
git clone https://github.com/joshmgrey/satellite-scheduler.git
cd satellite-scheduler
cp .env.example .env
docker compose up --build -d
```

The API runs at `http://localhost:8080`, for example `http://localhost:8080/api/satellites`.

### Option 2: Run locally with the .NET SDK

Start only the database container, store the connection string with .NET User Secrets, then apply migrations and run the API:

```bash
docker compose up -d db

dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Host=localhost;Port=5432;Database=satellite_scheduler;Username=<user>;Password=<password>" \
  --project src/SatelliteScheduler.Api

dotnet tool install --global dotnet-ef --version "10.*"
dotnet ef database update --project src/SatelliteScheduler.Api
dotnet run --project src/SatelliteScheduler.Api
```

Use the same username and password you set in `.env`.

### Run the tests

```bash
dotnet test
```

## Security Practices

- Database credentials are stored in `.env` (Docker) and .NET User Secrets (local), never in source control
- The API container runs as a non-root user
- The API waits for a healthy database before starting (Docker Compose health checks)

## Roadmap

- [x] Solution setup with API and test projects
- [x] PostgreSQL and EF Core setup
- [x] Satellites CRUD
- [x] Ground stations CRUD
- [x] Pass scheduling with overlap validation
- [x] Unit tests for pass scheduling
- [x] Telemetry endpoints
- [x] Containerize the API with Docker
- [x] Move credentials to environment variables and User Secrets
- [x] CI with GitHub Actions
- [ ] JWT authentication with roles
- [ ] Angular dashboard

## Author

**Josh Grey**
[GitHub](https://github.com/joshmgrey) · [LinkedIn](https://linkedin.com/in/joshmgrey6)