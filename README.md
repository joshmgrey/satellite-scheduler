# Satellite Scheduler

A REST API for scheduling contact windows ("passes") between satellites and ground stations, built with ASP.NET Core on .NET 10, Entity Framework Core, and PostgreSQL.

The goal is to model a simplified version of satellite ground operations: tracking satellites and ground stations, scheduling passes without conflicts, and recording basic telemetry.

> **Status:** In progress. This project is being built step by step as I learn the .NET ecosystem. The roadmap below shows what is done and what is planned.

## Tech Stack

- **Backend:** ASP.NET Core Web API (.NET 10, C#)
- **Data:** Entity Framework Core with PostgreSQL
- **Testing:** xUnit
- **Local environment:** Docker Compose for PostgreSQL
- **Frontend (planned):** Angular

## Planned Features

- **Satellites:** create, view, update, and delete satellites (name, NORAD ID, orbit type, status)
- **Ground stations:** manage stations with location and antenna capability
- **Passes:** schedule contact windows between a satellite and a ground station, with validation that prevents overlapping passes at the same station
- **Telemetry:** record and view basic health readings (battery, temperature, timestamp)
- **Authentication:** JWT-based auth with operator and viewer roles

## Project Structure

```
satellite-scheduler/
├── src/
│   └── SatelliteScheduler.Api/      # ASP.NET Core Web API
│       ├── Controllers/
│       ├── Models/
│       ├── Dtos/
│       ├── Services/
│       └── Data/                    # EF Core DbContext and migrations
├── tests/
│   └── SatelliteScheduler.Tests/    # xUnit tests
└── client/                          # Angular app (planned)
```

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (for PostgreSQL)

### Option 1: Run with Docker (recommended)

Requires [Docker Desktop](https://www.docker.com/products/docker-desktop/)

```bash
git clone https://github.com/joshmgrey/satellite-scheduler.git
cd satellite-scheduler
docker compose up --build -d
```

The API runs at `https://localhost:8080`, for example `https://localhost:8080/api/satellites`.

### Option 2: Run locally with the .NET SDK

```bash
# Clone the repository
git clone https://github.com/joshmgrey/satellite-scheduler.git
cd satellite-scheduler

# Build the solution
dotnet build

# Run the API
dotnet run --project src/SatelliteScheduler.Api

# Run the tests
dotnet test
```

Database setup instructions will be added once the EF Core integration is in place.

## Roadmap

- [x] Solution setup with API and test projects
- [x] PostgreSQL and EF Core setup
- [x] Satellites CRUD
- [x] Ground stations CRUD
- [x] Pass scheduling with overlap validation
- [x] Unit tests for pass scheduling
- [x] Telemetry endpoints
- [ ] JWT authentication with roles
- [ ] Angular dashboard
- [x] Containerize the API with Docker

## Author

**Josh Grey**
[GitHub](https://github.com/joshmgrey) · [LinkedIn](https://linkedin.com/in/joshmgrey6)
