# JourneyPlanner
A C# ASP.NET app that checks the best train journey from point A to point B while navigating station accessibility, such as lifts and step-free access.

## OpenRoute: Lagos Blue Line step-free journey planner

A prototype that lets a traveller search a journey between two Lagos Blue Line stations and see what station records say about step-free access. Every piece of access information shows a trust label, its source and the date it was checked. The app never calls a route "accessible", and it says so plainly when information is missing, out of date, or points to no suitable step-free route.

Built for the SheModelTech cohort project. **Live prototype:** [fill in the Vercel address]. The first request after a quiet period can take about a minute while the free-plan API wakes up.

> Station information comes from a desk audit dated December 2026. It is not live elevator or ramp status. Check with station staff if your journey depends on an elevator or ramp.

## What it does

- Journey search between any two of the five Blue Line stations (Marina, National Theatre, Iganmu, Alaba, Mile 2).
- A step-free finding for each journey, using the labels **Verified**, **Reported**, **Stale** and **Unknown**.
- Plain-language directions: start at the origin, ride in the stated direction, exit at the destination, with the listed elevators and ramps at each end.
- Clear messages for missing information, stale information, conflicting reports, and "No suitable step-free route".
- Station pages with every record, its label, source and check date, plus station notes such as entrance and detour warnings.
- Anonymous outage reports from travellers, shown as unconfirmed community reports. No accounts and no personal data.

## How trust labels work

| Label | Meaning |
|---|---|
| Verified | Confirmed by an official page or a site visit, with the date. Only these two sources can ever be Verified. |
| Reported | Comes from a desk audit or a community report. Never shown as confirmed. |
| Stale | Evidence older than the freshness limit: 90 days for facilities and platforms, 48 hours for outage reports. Stale is calculated when read, never stored. |
| Unknown | No usable information. The app says so and does not guess. |

A journey's outcome is one of: **Documented** (listed in station records), **Needs a fresh check**, **Not enough information**, or **No suitable step-free route**. A journey takes the weakest label and the worst outcome of its two end stations. A route is blocked only by fresh evidence that a facility is not present, or by an open outage confirmed by an official page or site visit. A community report shows as a caution and never blocks a route. Stale or unknown information never blocks a route; it asks for a check or says the information is unavailable.

Journey times are not shown, because the research does not establish them.

## Tech

| Part | Choice |
|---|---|
| API | C#, ASP.NET Core minimal API, Entity Framework Core, Npgsql |
| Database | PostgreSQL (Neon in production) |
| Web | Next.js, TypeScript, plain CSS with the OpenRoute design tokens |
| Tests | xUnit for the API. Playwright with axe-core for accessibility (see `docs/accessibility-testing.md`). |
| Hosting | Neon, Render (Docker) and Vercel. See `docs/deployment.md`. |

```
api/        ASP.NET Core API (Entities, Labels, Journeys, Outages, Endpoints, DTOs, Data/Seed)
api.Tests/  xUnit tests
web/        Next.js app
docs/       Decisions, data sources, limitations, test summary, deployment, demo script
```

## Run it locally

You need the .NET SDK, Node 20.9 or newer, and a PostgreSQL database (local, or a free Neon project).

1. **Database.** Create an empty PostgreSQL database.
2. **API.** In `api/`, set the connection string in the setting named `ConnectionStrings:[fill in name]`, for example with the environment variable `ConnectionStrings__[fill in name]`. In `appsettings.Development.json`, set `Cors:AllowedOrigins` to `["http://localhost:3000"]`. Then run:
   ```
   dotnet ef database update
   dotnet run
   ```
   In Development, the app loads the Blue Line and the station data on startup. Note the port it prints.
3. **Web.** In `web/`, copy `.env.local.example` to `.env.local`, set `NEXT_PUBLIC_API_BASE_URL` to the API's address (no trailing slash), then run:
   ```
   npm install
   npm run dev
   ```
   Open http://localhost:3000.
4. **Tests.** Run `dotnet test` in the repository root. For accessibility tests, see `docs/accessibility-testing.md`.

Optional demo setting: `SampleData:SeedOutages=true` adds one clearly marked sample outage on Marina's elevator, so the warning screens can be shown. It is off by default and the interface labels it "Sample".

## API

| Endpoint | Purpose |
|---|---|
| `GET /api/stations` | The stations in order, with area, label, outcome and open outage summary |
| `GET /api/stations/{code}` | One station with every record, label, source, date, notes and open outages |
| `GET /api/journeys?from=MAR&to=MIL&stepFree=true` | The planned journey, its step-free finding, and the plain-language guide |
| `POST /api/outage-reports` | An anonymous report. Rate limited to 5 per 10 minutes per visitor. |
| `GET /api/outage-reports` | Open reports, newest first. Notes are never returned. |
| `GET /healthz` | Health check |

## Privacy

No accounts, names, phone numbers or email addresses are collected. Report descriptions are optional, limited to 300 characters, rejected if they look like contact details, stored privately and never returned by the API. Rate limiting keeps visitor addresses in memory only.

## Documentation

- `docs/data-sources.md`: where the data comes from, its limits and gaps
- `docs/limitations.md`: what this prototype does not do
- `docs/test-summary.md`: test scenarios and results
- `docs/accessibility-testing.md`: accessibility checks
- `docs/deployment.md`: hosting and settings
- `docs/decisions.md`: the decisions made during the build
- `docs/demo-script.md`: a short demo walkthrough
- `docs/final-summary.md`: what works, what is limited, next steps

## Team and licence

Team: [fill in names and roles]. Licence: [fill in once the cohort's licensing requirements are confirmed].
