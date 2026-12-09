# Satellite Scheduler
 
![CI](https://github.com/joshmgrey/satellite-scheduler/actions/workflows/ci.yml/badge.svg) ![CodeQL](https://github.com/joshmgrey/satellite-scheduler/actions/workflows/codeql.yml/badge.svg)
 
A REST API and Angular dashboard for scheduling contact windows ("passes") between satellites and ground stations, built with ASP.NET Core on .NET 10, Entity Framework Core, PostgreSQL, and Angular.
 
The goal is to model a simplified version of satellite ground operations: tracking satellites and ground stations, scheduling passes without conflicts, and recording basic telemetry.
 
> **Status:** API, authentication, and Angular dashboard complete. See the roadmap below.
 
## Tech Stack
 
- **Backend:** ASP.NET Core Web API (.NET 10, C#)
- **Data:** Entity Framework Core with PostgreSQL
- **Security:** JWT bearer authentication with role-based authorization
- **Frontend:** Angular 22 (standalone components, signals, reactive forms)
- **Testing:** xUnit (API) and Vitest (client)
- **Containers:** Multi-stage Dockerfile and Docker Compose (API + PostgreSQL)
- **CI/CD:** GitHub Actions (API build, tests, and Docker image; Angular build and tests) and CodeQL scanning
 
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
- **Authentication and roles:**
  - **Viewer:** read-only access to all resources (default for new accounts)
  - **Operator:** full read and write access
- **Dashboard:** Angular client with login, a satellites list, and a pass schedule filterable by ground station; Operators can schedule and cancel passes with conflict errors shown inline, while Viewers get a read-only view. See [client/README.md](client/README.md).
- **Validation:** request validation returns `400`, missing or invalid tokens return `401`, insufficient roles return `403`, missing resources return `404`, and conflicts return `409`
 
## API Endpoints
 
All endpoints except `/api/auth/*` require a valid token. Write operations require the **Operator** role.
 
| Resource | Method | Route | Role |
|---|---|---|---|
| Auth | POST | `/api/auth/register` | Public |
| | POST | `/api/auth/login` | Public |
| Satellites | GET | `/api/satellites`, `/api/satellites/{id}` | Viewer |
| | POST, PUT, DELETE | `/api/satellites`, `/api/satellites/{id}` | Operator |
| Ground stations | GET | `/api/groundstations`, `/api/groundstations/{id}` | Viewer |
| | POST, PUT, DELETE | `/api/groundstations`, `/api/groundstations/{id}` | Operator |
| Passes | GET | `/api/passes` (filter with `?groundStationId=` or `?satelliteId=`), `/api/passes/{id}` | Viewer |
| | POST | `/api/passes`, `/api/passes/{id}/cancel` | Operator |
| Telemetry | GET | `/api/satellites/{satelliteId}/telemetry` (`?limit=`, default 50, max 500), `.../latest`, `.../{id}` | Viewer |
| | POST | `/api/satellites/{satelliteId}/telemetry` | Operator |
 
## Authentication
 
1. Register an account (new accounts are Viewers):
```http
POST /api/auth/register
{ "username": "alice", "password": "at-least-12-characters" }
```
2. Log in to receive a token:
```http
POST /api/auth/login
{ "username": "alice", "password": "at-least-12-characters" }
```
3. Send the token with each request:
```http
Authorization: Bearer <token>
```
 
Registration never assigns the Operator role. For local development, promote a user directly in the database:
 
```bash
docker exec -it satellite-scheduler-db psql -U <user> -d satellite_scheduler
```
```sql
UPDATE "Users" SET "Role" = 'Operator' WHERE "Username" = 'alice';
```
 
Log in again afterward, since the role is stored in the token.
 
## Project Structure
 
```
satellite-scheduler/
├── .github/workflows/               # CI and CodeQL
├── client/                          # Angular dashboard
├── src/
│   └── SatelliteScheduler.Api/      # ASP.NET Core Web API
│       ├── Controllers/
│       ├── Models/
│       ├── Dtos/
│       ├── Services/                # Business logic, scheduling rules, auth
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
 
Database credentials and the JWT signing key are kept out of source control. Copy the example file:
 
```bash
cp .env.example .env
```
 
Then set your own values in `.env`. `JWT_KEY` must be at least 32 bytes; you can generate one with:
 
```bash
openssl rand -base64 48
```
 
The API refuses to start if the key is missing or too short.
 
### Option 1: Run with Docker (recommended)
 
```bash
git clone https://github.com/joshmgrey/satellite-scheduler.git
cd satellite-scheduler
cp .env.example .env    # then edit .env
docker compose up --build -d
```
 
The API runs at `http://localhost:8080`, for example `http://localhost:8080/api/auth/login`.
 
### Option 2: Run locally with the .NET SDK
 
Start only the database container, store secrets with .NET User Secrets, then apply migrations and run the API:
 
```bash
docker compose up -d db
 
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Host=localhost;Port=5432;Database=satellite_scheduler;Username=<user>;Password=<password>" \
  --project src/SatelliteScheduler.Api
 
dotnet user-secrets set "Jwt:Key" "<same key as JWT_KEY in .env>" \
  --project src/SatelliteScheduler.Api
 
dotnet tool install --global dotnet-ef --version "10.*"
dotnet ef database update --project src/SatelliteScheduler.Api
dotnet run --project src/SatelliteScheduler.Api
```
 
Use the same username and password you set in `.env`.
 
### Run the dashboard
 
With the API running locally (Option 2), start the Angular client:
 
```bash
cd client
npm install
npm start
```
 
The dashboard runs at `http://localhost:4200` and forwards `/api` requests to the API.
 
### Run the tests
 
```bash
dotnet test                              # API
cd client && npx ng test --watch=false   # Angular client
```
 
## Security Practices
 
- Passwords are hashed with ASP.NET Core's `PasswordHasher` (salted PBKDF2); plain-text passwords are never stored
- JWT bearer authentication validates issuer, audience, signing key, and expiration
- Role-based authorization: Viewers are read-only, Operators can write, and registration cannot grant the Operator role
- Login errors do not reveal whether the username or password was wrong
- Secrets (database credentials, JWT signing key) live in `.env` (Docker) and .NET User Secrets (local), never in source control
- The API validates its JWT key at startup and fails fast if it is missing or too short
- The dashboard hides actions a user's role can't perform, but the API enforces every role check and returns `403` regardless of the client
- The API container runs as a non-root user
- CodeQL static analysis and Dependabot run on the repository
 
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
- [x] JWT authentication with roles
- [x] Angular dashboard
 
## Author
 
**Josh Grey**
[GitHub](https://github.com/joshmgrey) · [LinkedIn](https://linkedin.com/in/joshmgrey6)