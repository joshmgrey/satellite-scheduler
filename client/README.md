# Satellite Scheduler Dashboard

Angular front end for the [Satellite Scheduler API](../README.md), built with Angular 22 using standalone components, signals, reactive forms, and the built-in control flow syntax.

## Run locally

Start the API first (see the [main README](../README.md)), then from this folder:

```bash
npm install
npm start
```

The app runs at `http://localhost:4200`. Requests to `/api` are forwarded to the API at `http://localhost:5141` through `proxy.conf.json`, so no CORS setup is needed during development.

## Features

- Login with JWT authentication
- HTTP interceptor that attaches the token to every API request and returns to the login page on a `401`
- Route guard that redirects signed-out users to the login page
- Navigation bar showing the signed-in user and role, with logout
- Satellites list
- Passes schedule with times in UTC, filterable by ground station
- Role-based views:
  - **Operators** can schedule passes and cancel scheduled passes. Validation and scheduling conflicts from the API (overlapping passes, inactive stations) are shown inline.
  - **Viewers** see a read-only schedule.

The UI hides actions a user's role can't perform, but authorization is enforced by the API: write endpoints return `403` for non-Operators regardless of what the client sends.

## Structure

```
src/app/
├── core/          # Auth service, HTTP interceptor, route guard
├── login/         # Login page
├── satellites/    # Satellites list
└── passes/        # Pass schedule, filter, and Operator scheduling/cancel actions
```

## Build and test

```bash
npm run build    # production build to dist/
npm test         # unit tests (Vitest)
```
