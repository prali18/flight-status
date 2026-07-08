# Flight Status Tracker - SkyRoute Platform

## Overview

A Flight Status lookup feature for the SkyRoute support platform. A support agent enters a flight number and date; the system queries two stub providers (AeroTrack and QuickFlight), normalises their responses into a unified status model, and displays the result with colour-coded status badges.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- No external APIs, databases, credentials, or internet connection required

## How to Run

```bash
cd FlightStatus.Api
dotnet run
```

Open your browser at: **http://localhost:5100**

The application serves both the API and the frontend from the same host.

## How to Run Tests

```bash
dotnet test
```

## Project Structure

```
flight-status/
├── README.md                  # This file
├── spec.md                    # Data models and interface contracts
├── prompts.md                 # AI prompts used, with notes on decisions
├── reflection.md              # What I would improve with more time
├── FlightStatus.sln
├── FlightStatus.Api/          # .NET 8 Minimal API (backend)
│   ├── Models/                # Domain models (enums, records)
│   ├── Interfaces/            # IFlightStatusProvider abstraction
│   ├── Providers/             # AeroTrack and QuickFlight stubs
│   ├── Services/              # Normaliser and Merger logic
│   └── Endpoints/             # API endpoint mapping
├── FlightStatus.Tests/        # xUnit tests (unit + integration)
│   ├── Models/
│   ├── Providers/
│   ├── Services/
│   └── Endpoints/
└── flight-status-ui/          # Plain HTML/CSS/JS frontend
    ├── index.html
    ├── css/styles.css
    └── js/app.js
```

## API Reference

### GET /flights/status

Query a flight's current status.

**Query Parameters:**

| Parameter     | Required | Format     | Example    |
|---------------|----------|------------|------------|
| flightNumber  | Yes      | String     | SR100      |
| date          | Yes      | yyyy-MM-dd | 2026-07-08 |

**Response (200 OK):**

```json
{
  "flightNumber": "SR100",
  "date": "2026-07-08",
  "status": 0,
  "scheduledDeparture": "2026-07-08T10:00:00Z",
  "actualDeparture": "2026-07-08T10:05:00Z",
  "scheduledArrival": "2026-07-08T13:00:00Z",
  "actualArrival": "2026-07-08T13:02:00Z",
  "terminal": "T1",
  "gate": "A5",
  "delayReason": null,
  "lastUpdatedUtc": "2026-07-08T09:30:00Z",
  "message": null
}
```

**Status Enum Values:** 0 = OnTime, 1 = Delayed, 2 = Cancelled, 3 = Diverted, 4 = Unknown

**Error Response (400):**

```json
{
  "error": "flightNumber is required."
}
```

## Test Flight Numbers

| Flight | AeroTrack Status | QuickFlight Status | Unified Status | Notes                          |
|--------|------------------|--------------------|----------------|--------------------------------|
| SR100  | ON_SCHEDULE      | Punctual           | OnTime         | Full details from AeroTrack    |
| SR200  | LATE             | Behind Schedule    | Delayed        | 45 min delay, ATC restrictions |
| SR300  | CANCELLED        | Not Operating      | Cancelled      | Severe weather                 |
| SR400  | REROUTED         | Alternate Landing  | Diverted       | Fog at destination             |
| SR500  | (no data)        | (no data)          | Unknown        | Neither provider has data      |

## Assumptions

- Stubs are deterministic by flight number (same result regardless of date)
- AeroTrack provides richer data (terminal, gate, delay reason); QuickFlight is minimal
- The 15-minute rule for OnTime/Delayed classification uses actual times when available
- When both providers have the same timestamp, AeroTrack (richer data) is preferred
- No authentication, persistence, or real API calls required
- Application runs fully offline

## Technology Stack

- **Backend**: .NET 8 Minimal API (C#)
- **Frontend**: Plain HTML/CSS/JavaScript (no build tools)
- **Tests**: xUnit with WebApplicationFactory for integration tests
- **AI Tooling**: GitHub Copilot (IDE-integrated)
