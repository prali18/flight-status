# Flight Status Tracker - Specification

## 1. Problem Statement

Build a Flight Status lookup feature for the SkyRoute support platform. A support agent enters a flight number and date; the system queries two stub providers, normalises their responses into a unified status model, and displays the result.

## 2. Functional Requirements

### 2.1 Providers

| Provider    | Detail Level                                                        | lastUpdatedUtc |
|-------------|---------------------------------------------------------------------|----------------|
| AeroTrack   | Full — status, scheduled & actual times, terminal, gate, delay reason | Present        |
| QuickFlight | Minimal — status and scheduled times only                            | Present        |

Both providers use different status vocabularies. Both are normalised into the unified enum below.

### 2.2 Unified Status Model

| Status    | Rule                                                           |
|-----------|----------------------------------------------------------------|
| OnTime    | Departure or arrival within 15 minutes of schedule             |
| Delayed   | Departure or arrival pushed beyond 15 minutes                  |
| Cancelled | Flight will not operate                                        |
| Diverted  | Flight landed at a different airport                           |
| Unknown   | No usable status returned by either provider                   |

### 2.3 Merge Rules

- If both providers return a result, prefer the one with the later `lastUpdatedUtc`
- If only one provider responds, use that result
- If neither responds, return Unknown with a clear message

### 2.4 API

- **Endpoint**: `GET /flights/status?flightNumber={code}&date={yyyy-MM-dd}`
- Queries both stubs, normalises, merges, returns unified `FlightStatusResult`
- Returns 400 if `flightNumber` or `date` is missing or invalid
- Uses `IFlightStatusProvider` interface with two DI-injected stub implementations
- Stubs are deterministic and cover multiple status scenarios

### 2.5 Frontend

- Search form: flight number + date
- Result card: status with colour coding
  - Green: OnTime
  - Amber: Delayed
  - Red: Cancelled / Diverted
  - Grey: Unknown
- AeroTrack-only fields (gate, terminal, delay reason) shown only when present
- Clear error state when the API fails

## 3. Non-Functional Requirements

- No real flight APIs, credentials, auth, or persistence
- Must run fully offline on a local machine
- No external dependencies beyond .NET 8 SDK

## 4. Tech Stack

| Layer    | Technology                        |
|----------|-----------------------------------|
| Backend  | .NET 8 Minimal API (C#)           |
| Frontend | Plain HTML/CSS/JavaScript          |
| Tests    | xUnit + WebApplicationFactory      |
| AI Tool  | GitHub Copilot (IDE-integrated)    |

## 5. Architecture

```
Browser (HTML/JS)
     |
     | GET /flights/status?flightNumber=XX&date=YYYY-MM-DD
     v
.NET 8 Minimal API
     |
     |--- IFlightStatusProvider (DI, queried in parallel)
     |         |--- AeroTrackProvider (full-detail stub)
     |         |--- QuickFlightProvider (minimal stub)
     |
     |--- FlightStatusNormaliser (vocabulary mapping + 15-min rule)
     |--- FlightStatusMerger (merge rules: prefer latest timestamp)
     |
     v
FlightStatusResult (JSON response)
```

## 6. Data Design

### 6.1 Provider Vocabulary Mapping

**AeroTrack** (SCREAMING_CASE):
- `ON_SCHEDULE` → OnTime
- `LATE` → Delayed
- `CANCELLED` → Cancelled
- `REROUTED` → Diverted

**QuickFlight** (Title Case):
- `Punctual` → OnTime
- `Behind Schedule` → Delayed
- `Not Operating` → Cancelled
- `Alternate Landing` → Diverted

### 6.2 Deterministic Test Data

| Flight | AeroTrack          | QuickFlight        | Unified   |
|--------|--------------------|--------------------|-----------|
| SR100  | ON_SCHEDULE        | Punctual           | OnTime    |
| SR200  | LATE (45 min)      | Behind Schedule    | Delayed   |
| SR300  | CANCELLED          | Not Operating      | Cancelled |
| SR400  | REROUTED           | Alternate Landing  | Diverted  |
| SR500  | (no data)          | (no data)          | Unknown   |

### 6.3 Response Model

```json
{
  "flightNumber": "string",
  "date": "string (yyyy-MM-dd)",
  "status": "int (0=OnTime, 1=Delayed, 2=Cancelled, 3=Diverted, 4=Unknown)",
  "scheduledDeparture": "datetime?",
  "actualDeparture": "datetime?",
  "scheduledArrival": "datetime?",
  "actualArrival": "datetime?",
  "terminal": "string?",
  "gate": "string?",
  "delayReason": "string?",
  "lastUpdatedUtc": "datetime?",
  "message": "string?"
}
```

## 7. Error Handling

| Scenario                   | HTTP Status | Response Body                              |
|----------------------------|-------------|---------------------------------------------|
| Missing flightNumber       | 400         | `{ "error": "flightNumber is required." }` |
| Missing date               | 400         | `{ "error": "date is required." }`         |
| Invalid date format        | 400         | `{ "error": "date must be in yyyy-MM-dd format." }` |
| No provider data           | 200         | Result with status=Unknown and message     |

## 8. Project Structure

```
FlightStatusTracker/
├── src/
│   ├── FlightStatusTracker.Core/       # Domain: models, interfaces, services, providers
│   └── FlightStatusTracker.Api/        # Host: endpoints, static frontend (wwwroot)
├── tests/
│   ├── FlightStatusTracker.Core.Tests/ # Unit tests
│   └── FlightStatusTracker.Api.Tests/  # Integration tests
├── spec.md                             # This file
├── prompts.md                          # AI usage log
└── README.md                           # Setup and run instructions
```

## 9. Assumptions and Constraints

- Stubs are in-memory; no database or file I/O
- Same flight number always returns the same data regardless of date
- AeroTrack typically has a later `lastUpdatedUtc` than QuickFlight (richer data wins merge)
- The 15-minute rule uses actual vs. scheduled times when available; falls back to vocabulary mapping
- Cancelled and Diverted statuses bypass the time-based rule entirely
- Frontend is served from the same ASP.NET Core host (no CORS needed)
